# System Design Document (SDD) - Assessment Tools (`atools`)

**Version:** 1.0  
**Target Runtime:** .NET 10  
**Repository:** `assessment_tools` (`atools`)  
**Document Purpose:** Definición técnica exhaustiva del diseño del sistema, arquitectura de módulos, contratos de datos, flujos de trabajo CLI y suite de pruebas para evitar re-análisis en iteraciones futuras.

---

## 1. Visión General del Sistema

**Assessment Tools (`atools`)** es una aplicación de consola extensible desarrollada en C# (.NET 10) orientada a la automatización del proceso de evaluación educativa y generación de pruebas para plataformas VLE (*Virtual Learning Environment*) como **Moodle** (o Aules) y flujos de trabajo docentes independientes.

### Capacidades Principales
1. **Generador de Rúbricas (`RG` - Rubric Generator):**
   - Normalización de nombres de carpetas de entregas de estudiantes (soporte para caracteres Unicode, remoción de acentos, coincidencia heurística y difusa basada en alias/CSV).
   - Descompresión automática de archivos ZIP entregados por los alumnos.
   - Generación masiva de plantillas de rúbricas individuales en formato Excel (`.xlsx`) asignadas a cada estudiante.
2. **Generador de Evaluación (`AG` - Assessment Generator):**
   - Agregación y recolección automatizada de datos de rúbricas evaluadas (`.xlsx`) usando rangos nombrados (`mark`, `items`, `itemsweight`, `itemsmark`).
   - Exportación multicanal a distintos formatos y plataformas:
     - **Moodle XML (`moodlexml`):** Estructura XML nativa para importación de calificaciones y retroalimentación HTML en Moodle.
     - **Moodle CSV (`moodlecsv`):** Formato simplificado CSV codificado en UTF-8.
     - **Correo Electrónico (`email`):** Envío masivo mediante SMTP seguro (TLS/SSL con credenciales cifradas AES-256) renderizando la rúbrica Excel como tabla HTML estilizada.
     - **Resumen Excel (`xlsx`):** Generación de libro resumen matricial con formato profesional (`StylesPackageBN`).
3. **Generador de Cuestionarios (`QG` - Quiz Generator):**
   - Transformación de bancos de preguntas redactados en sintaxis accesible YAML (`block-theme.yaml`) a bancos XML estandarizados de Moodle.
   - Generación automática de jerarquía de categorías de curso (`$course$/top/block/theme`).
   - Cálculo dinámico de ponderaciones para preguntas de opción múltiple (*multichoice*) con penalización proporcional por fallos.
   - Agregación automática de cuestionarios individuales en un banco global unificado (`UnionBancosDePreguntas.xml`).
4. **Procesador de Pruebas Unitarias (`TP` - Test Processor):**
   - Descompresión y normalización de carpetas de entregas ZIP de estudiantes (proceso idéntico a `RG`).
   - Descubrimiento y ejecución automatizada de suites de pruebas unitarias de .NET por cada ejercicio entregado por el alumno.
   - Evaluación y registro automático de calificaciones ("x de y" o "Errores de compilación") en las celdas de las columnas "Apto" / "No Apto" del fichero de rúbrica `.xlsx` (`_rubrix.xlsx` / `_rubric.xlsx`), recalculando automáticamente las casillas y fórmulas dependientes mediante `Calculate()`.
   - Agregación final automática equivalente al comando `AG` (`atools ag -v -s alumnos.csv -p xlsx`) para consolidar las calificaciones de todo el grupo en un único informe matriz Excel.

---

## 2. Arquitectura de Proyectos y Dependencias

La solución `atools.slnx` se compone de tres proyectos de C#:

```mermaid
graph TD
    ConsoleApp["ConsoleApp (atools.exe / atools.dll)<br/>CLI Entry Point & Core Domain"]
    SheetWrapper["SheetWrapper (SheetWrapper.dll)<br/>EPPlus Abstraction & HTML Exporter"]
    Test["Test (Test.dll)<br/>xUnit Integration & Unit Test Suite"]

    ConsoleApp -->|Referencias| SheetWrapper
    Test -->|Referencias| ConsoleApp
    SheetWrapper -->|Usa NuGet| EPPlus["EPPlus (v7+)"]
    ConsoleApp -->|Usa NuGet| YamlDotNet["YamlDotNet"]
    ConsoleApp -->|Usa NuGet| MailKit["MailKit / MimeKit"]
    Test -->|Usa NuGet| xUnit["xUnit v2.9.3 & Test SDK"]
```

### Estructura de Directorios del Código Fuente

```txt
assessment_tools/
├── atools.slnx                      # Solución .NET 10
├── README.md                        # Guía de usuario rápida
├── SYSTEM_DESIGN_DOCUMENT.md        # Documentación de diseño del sistema (este documento)
├── ConsoleApp/                      # Ejecutable CLI principal
│   ├── Program.cs                   # Punto de entrada (Main, captura de excepciones globales)
│   ├── Commands/                    # Procesamiento y opciones de comandos CLI
│   │   ├── CommandManager.cs        # Dispatcher principal de comandos
│   │   ├── CommandOptions.cs        # Clase base abstracta de parsing de opciones
│   │   ├── RG/                      # Comando RUBRIC_GENERATOR
│   │   │   ├── RubricGeneratorOptions.cs
│   │   │   └── RubricGenerator.cs
│   │   ├── AG/                      # Comando ASSESSMENT_GENERATOR
│   │   │   ├── AssessmentGeneratorOptions.cs
│   │   │   ├── AssessmentGenerator.cs
│   │   │   ├── AssessGeneratorCommon.cs
│   │   │   ├── AssessmentGeneratorToBook.cs
│   │   │   ├── AssessmentGeneratorToEMail.cs
│   │   │   ├── AssessmentGeneratorToMoodleCsv.cs
│   │   │   ├── AssessmentGeneratorToMoodleXml.cs
│   │   │   └── AssessmentPlatform.cs
│   │   ├── QG/                      # Comando QUIZ_GENERATOR
│   │   │   ├── QuizGeneratorOptions.cs
│   │   │   └── QuizGenerator.cs
│   │   └── TP/                      # Comando TEST_PROCESSOR
│   │       ├── TestProcessorOptions.cs
│   │       └── TestProcessor.cs
│   ├── Data/                        # Modelos de dominio y recolección
│   │   ├── Student/
│   │   │   ├── Student.cs           # Entidad Alumno
│   │   │   ├── StudentsData.cs      # Lector de CSV de alumnos e integrador de alias
│   │   │   └── StudentsDataException.cs
│   │   └── Assessment/
│   │       ├── AssessableCriterion.cs
│   │       ├── AssessableCriterionRegistry.cs
│   │       ├── EntityDataAssessed.cs
│   │       ├── GroupAssessmentData.cs
│   │       └── IEntityInfoToAssess.cs
│   └── Utilities/                   # Helpers transversales
│       ├── ConsoleE.cs              # Manejo de consola y colores
│       ├── Credentials.cs           # Cifrado AES-256 de credenciales SMTP
│       ├── CsvFileReader.cs         # Lector robusto de CSV
│       ├── MailSender.cs            # Helper de envío SMTP con MailKit
│       ├── PathE.cs                 # Resolutor de rutas de ejecutable
│       ├── SmtpServerCredentials.cs # Modelo y persistencia JSON de SMTP
│       └── QuizGen/                 # Generación de Moodle XML para Quiz
│           ├── Answer.cs
│           ├── QuestionType.cs
│           ├── Quiz.cs
│           ├── QuizQuestion.cs
│           └── QuizGeneratorMock.cs
├── SheetWrapper/                    # Abstracción de Hojas de Cálculo (EPPlus)
│   ├── Book.cs                      # Envoltorio de ExcelPackage
│   ├── Sheet.cs                     # Envoltorio de ExcelWorksheet y rangos
│   ├── CellAddress.cs               # Coordenadas de celdas
│   ├── CellRange.cs                 # Operaciones sobre rangos de celdas
│   ├── CellRangeAddress.cs          # Rangos delimitados
│   ├── CellStyle.cs                 # Aplicación de estilos visuales
│   ├── SheetToHtml.cs               # Exportador de Sheet a HTML estilizado
│   ├── StylesPackageBN.cs           # Estilos corporativos predefinidos
│   └── SpreadSheetException.cs
└── Test/                            # Suite de pruebas automatizadas
    ├── TestDeUnidad.cs              # Casos de prueba xUnit
    ├── Preparacion.cs               # Fixtures de prueba e inicializador de assets
    └── assets/                      # Archivos de datos para testing (rg, ag, qg, tp)
```

---

## 3. Especificación de Comandos CLI

El ejecutable `atools` acepta subcomandos con sintaxis POSIX/GNU.

### 3.1 `atools RG` (Rubric Generator)
Genera copias de la plantilla de rúbrica `.xlsx` para cada carpeta de alumno identificada.

* **Sintaxis:** `atools RG <opciones>` (o `atools RUBRIC_GENERATOR <opciones>`)
* **Opciones:**
  | Opción Corta | Opción Larga | Obligatorio | Descripción |
  | :--- | :--- | :---: | :--- |
  | `-r` | `--rubricTemplateFile` | **Sí** | Archivo `.xlsx` plantilla de rúbrica a clonar. |
  | `-s` | `--studentNamesFile` | No | Archivo CSV (delimitado por `;` o `,`) con la lista oficial de estudiantes. |
  | `-n` | `--normalized` | No | Fuerza normalización de nombres de carpetas a Unicode Form C, mayúsculas y quita sufijos/acentos. |
  | `-v` | `--verbose` | No | Imprime traza detallada del proceso en consola. |
  | `-t` | `--test` | No | Modo test (lanza excepciones ante ambigüedades en lugar de solicitar confirmación interactiva). |

### 3.2 `atools AG` (Assessment Generator)
Recopila la información de las rúbricas evaluadas y genera el informe de evaluación en la plataforma objetivo.

* **Sintaxis:** `atools AG <opciones>` (o `atools ASSESSMENT_GENERATOR <opciones>`)
* **Opciones:**
  | Opción Corta | Opción Larga | Obligatorio | Descripción |
  | :--- | :--- | :---: | :--- |
  | `-s` | `--studentNamesFile` | **Sí** | Archivo CSV con los datos de los estudiantes. |
  | `-p` | `--platform` | **Sí** | Plataforma/formato destino: `moodlexml`, `moodlecsv`, `email`, `xlsx`. |
  | `-n` | `--assignmentName` | No | Nombre de la tarea/evaluación (Por defecto: nombre de la carpeta actual). |
  | `-v` | `--verbose` | No | Muestra salida detallada en consola. |
  | `-t` | `--test` | No | Modo test sin interacciones. |

### 3.3 `atools QG` (Quiz Generator)
Recorre recursivamente los archivos `.yaml` del directorio actual y genera cuestionarios XML para Moodle.

* **Sintaxis:** `atools QG <opciones>` (o `atools QUIZ_GENERATOR <opciones>`)
* **Opciones:**
  | Opción Corta | Opción Larga | Obligatorio | Descripción |
  | :--- | :--- | :---: | :--- |
  | `-o` | `--outputFolder` | **Sí** | Directorio donde se escribirán los archivos XML generados. |
  | `-v` | `--verbose` | No | Salida detallada en consola. |
  | `-t` | `--test` | No | Modo de prueba. |

### 3.4 `atools TP` (Test Processor)
Ejecuta los proyectos de test unitarios de .NET entregados por cada alumno para cada ejercicio, registra el resultado ("x de y" o "Errores de compilación") en las columnas "Apto"/"No Apto" de la rúbrica `.xlsx`, recalcula automáticamente las fórmulas de las casillas dependientes con `Calculate()` y realiza la agregación final equivalente a `AG`.

* **Sintaxis:** `atools TP <opciones>` (o `atools TEST_PROCESSOR <opciones>`)
* **Opciones:**
  | Opción Corta | Opción Larga | Obligatorio | Descripción |
  | :--- | :--- | :---: | :--- |
  | `-r` | `--rubricTemplateFile` | **Sí** | Archivo `.xlsx` plantilla de rúbrica (`_rubrix.xlsx` / `_rubric.xlsx`) a clonar por alumno. |
  | `-s` | `--studentNamesFile` | **Sí** | Archivo CSV (delimitado por `;` o `,`) con la lista oficial de estudiantes. |
  | `-n` | `--normalized` | No | Fuerza normalización de nombres de carpetas a Unicode Form C, mayúsculas y quita sufijos/acentos. |
  | `-v` | `--verbose` | No | Imprime traza detallada del proceso y ejecución de tests en consola. |
  | `-t` | `--test` | No | Modo test (lanza excepciones ante ambigüedades en lugar de solicitar confirmación interactiva). |

---

## 4. Flujos de Trabajo y Algoritmos Clave

### 4.1 Flujo del Rubric Generator (`RG`)

```mermaid
flowchart TD
    A[Inicio: atools RG] --> B[Cargar lista de carpetas en directorio actual]
    B --> C{¿Se especificó --studentNamesFile?}
    
    C -- Sí --> D[Parsear CSV de estudiantes con alias Name, ID, NickName, GitHubLogin]
    D --> E[Asociar carpetas entregadas con estudiantes usando Coincidencia Heurística/Difusa]
    E --> F[Renombrar carpetas coincidentes al Nombre Oficial del Estudiante]
    F --> G[Eliminar carpetas no asociadas previo aviso o confirmación]
    
    C -- No --> H[Normalizar nombres de carpetas: remoción de acentos, mayúsculas, quitar sufijos _ID]
    
    G --> I[Descomprimir archivos .zip encontrados dentro de cada carpeta de alumno]
    H --> I
    I --> J[Copiar plantilla de rúbrica .xlsx a cada carpeta de alumno con el nombre student.xlsx]
    J --> K[Fin: Rúbricas generadas]
```

#### Algoritmo de Normalización y Coincidencia de Alias
El método `NamedToDeliveredFolderAsociation` realiza una búsqueda en dos niveles:
1. **Subcadena:** Compara el nombre de carpeta limpio (`NormalizeFolderName()`) con los alias conocidos del alumno (`Name`, `MoodleFolderName` [Convertido de *Apellidos, Nombre* a *Nombre Apellidos*], `ID`, `NickName`, `GitHubLogin`).
2. **Heurística:** Si no hay coincidencia directa, divide el nombre de la carpeta por separadores (` ,;_-`) y busca palabras clave coincidentes.
3. En caso de múltiples coincidencias en ejecución normal se le pregunta al usuario por consola; en modo `--test` se lanza `GeneratorException`.

---

### 4.2 Flujo del Assessment Generator (`AG`)

```mermaid
flowchart TD
    A[Inicio: atools AG] --> B[Cargar estudiantes desde CSV]
    B --> C[Buscar archivos .xlsx que coincidan con Nombre.xlsx]
    C --> D{Seleccionar Plataforma -p}

    D -- moodlexml --> E[Leer celda/rango 'mark' y convertir Hoja a HTML]
    E --> F[Escribir moodle.xml con tags result, assignment, student ID, score, feedback CDATA]

    D -- moodlecsv --> G[Leer celda/rango 'mark']
    G --> H[Escribir moodle.csv con Nombre, Correo, Actividad, Calificación]

    D -- email --> I[Cargar/solicitar credenciales SMTP cifradas]
    I --> J[Convertir Hoja Excel a HTML con SheetToHtml]
    J --> K[Enviar correo electrónico por cliente SMTP MailKit a cada alumno]

    D -- xlsx --> L[Recolectar criterios 'items' y 'itemsweight' de la primera rúbrica]
    L --> M[Construir resumen matricial con StylesPackageBN y guardar AssignmentName.xlsx]
```

---

### 4.3 Flujo del Quiz Generator (`QG`)

```mermaid
flowchart TD
    A[Inicio: atools QG] --> B[Buscar recursivamente archivos *.yaml]
    B --> C[Para cada archivo YAML]
    C --> D[Deserializar YAML a objeto Quiz]
    D --> E[Inyectar Pregunta 1: Categoria $course$/top/bloque/tema según nombre del archivo]
    E --> F[Inyectar Pregunta 2: Instrucciones Generales de la prueba]
    F --> G[Procesar preguntas Multichoice]
    G --> H[Calcular % positivo = 100 / N_correctas y % negativo = -100 / N_incorrectas]
    H --> I[Guardar archivo XML individual en outputFolder]
    I --> J[Acumular preguntas en Banco Global]
    J --> K[Guardar UnionBancosDePreguntas.xml en outputFolder]
```

---

### 4.4 Flujo del Test Processor (`TP`)

```mermaid
flowchart TD
    A[Inicio: atools TP] --> B{¿Se especificó --studentNamesFile?}
    
    B -- Sí --> C[Parsear CSV de estudiantes y asociar carpetas de entregas]
    C --> D[Renombrar carpetas al Nombre Oficial del Estudiante]
    
    B -- No --> E[Normalizar nombres de carpetas]
    
    D --> F[Descomprimir archivos .zip en cada carpeta de alumno]
    E --> F
    
    F --> G[Leer _rubrix.xlsx para identificar filas de ítems/ejercicios y celdas Apto/No Apto]
    
    G --> H[Iterar por cada alumno y por cada ejercicio/ítem de evaluación]
    
    H --> I[Buscar proyecto de test .NET correspondiente al ejercicio N]
    I --> J{¿Se encontró proyecto de test?}
    
    J -- Sí --> K[Ejecutar tests unitarios con dotnet test]
    K --> L{¿Compilación exitosa?}
    
    L -- Sí --> M{¿Pasó >= 50% de los tests?}
    M -- Sí --> N[Escribir 'x de y' en columna Apto y dejar limpia No Apto con null]
    M -- No --> O[Escribir 'x de y' en columna No Apto y dejar limpia Apto con null]
    
    L -- No --> P[Escribir 'Errores de compilación' en columna No Apto y dejar limpia Apto con null]
    
    J -- No --> Q[Omitir ítem o continuar con siguiente ejercicio]
    
    N --> CALC[Recalcular fórmulas del libro: studentBook.Calculate()]
    O --> CALC
    P --> CALC
    Q --> CALC

    CALC --> R[Guardar rúbrica clonada Nombre_Alumno.xlsx]
    
    R --> S{¿Se especificó --studentNamesFile?}
    S -- Sí --> T[Invocar automáticamente AG: atools ag -v -s alumnos.csv -p xlsx]
    S -- No --> U[Fin: Procesamiento TP completado]
    T --> U
```

---

## 5. Contratos de Datos y Esquemas

### 5.1 Estructura del CSV de Estudiantes (`--studentNamesFile`)
Delimitado por `;` o `,`. Las columnas requeridas para funcionamiento completo son:
* `Name` **(Obligatorio):** Nombre completo del alumno (Formato estándar: `APELLIDOS, NOMBRE`).
* `ID` **(Obligatorio):** Identificador único o NIA (usado para Moodle XML y mapeo de tareas).
* `Mail` **(Requerido para `moodlecsv` y `email`):** Dirección de correo electrónico.
* `NickName` *(Opcional):* Alias corto del alumno.
* `GitHubLogin` *(Opcional):* Usuario de GitHub (útil para entregas vía GitHub Classroom/Roaster).
* `Group` *(Opcional):* Grupo o clase del estudiante.

### 5.2 Formato de Archivos de Rúbrica (`_rubrix.xlsx` / `_rubric.xlsx`) y Requisitos para `AG`

Los archivos de rúbrica (`_rubrix.xlsx` o `_rubric.xlsx`) son plantillas de hoja de cálculo en formato Excel que definen la estructura de evaluación de una prueba o tarea. Su ciclo de vida abarca desde la plantilla base utilizada por `RG` hasta los archivos individuales evaluados que procesa `AG`:

1. **Plantilla Base (`_rubrix.xlsx` / `_rubric.xlsx`):** Archivo de origen proporcionado al comando `RG` mediante el parámetro `-r`.
2. **Instanciación por Alumno:** Durante la ejecución de `RG`, la plantilla se clona en el directorio de cada estudiante asignándole el nombre exacto del alumno: `{Nombre_Estudiante}.xlsx` (por ejemplo, `MUÑOZ SÁNCHEZ, MARÍA.xlsx`).
3. **Consumo por `AG`:** El comando `AG` busca en el directorio actual los archivos `.xlsx` cuyo nombre coincida con el campo `Name` presente en el CSV de estudiantes (`--studentNamesFile`).

#### Características Principales para el Correcto Funcionamiento del Comando `AG`

Para que el comando `AG` (Assessment Generator) procese correctamente las rúbricas y genere las calificaciones/informes sin errores, las plantillas `.xlsx` deben cumplir obligatoriamente con las siguientes especificaciones técnicas:

##### 1. Coincidencia Exacta de Nombres de Archivo
* Cada archivo de rúbrica evaluado en el directorio de trabajo debe nombrarse estrictamente como `{s.Name}.xlsx`, donde `s.Name` es el valor de la columna `Name` del archivo CSV de alumnos.
* Si un archivo Excel no coincide exactamente con algún nombre de estudiante registrado en el CSV, el comando `AG` lo ignorará (o emitirá una advertencia si se ejecuta con `--verbose`).

##### 2. Rangos Nombrados Obligatorios (*Named Ranges*)
El motor de abstracción de Excel (`SheetWrapper` / `EPPlus`) requiere que la hoja principal (`MainSheet`) contenga cuatro **Rangos Nombrados** (*Defined Names*) bien delimitados:

| Rango Nombrado | Tipo de Rango | Contenido y Propósito | Requisito de Formato / Parseo |
| :--- | :--- | :--- | :--- |
| `mark` | Celda única (1x1) | Calificación o nota final global del estudiante. | Valor numérico parseable (`double.Parse()`). |
| `items` | Rango 1D (vector vertical/horizontal) | Descripciones o enunciados de cada criterio de evaluación. | Texto descriptivo. Saltos de línea (`\n`) se reemplazan automáticamente por espacios. |
| `itemsweight` | Rango 1D (vector coincidente con `items`) | Peso porcentual asignado a cada criterio. | Texto conteniendo número entero porcentual (ej. `20%`). `AG` extrae los dígitos usando la Regex `\d+`. |
| `itemsmark` | Rango 1D (vector coincidente con `items`) | Nota parcial obtenida por el alumno en cada criterio. | Valor numérico parseable (`double.Parse()`). |

##### 3. Correspondencia 1 a 1 e Alineación Secuencial
* Los rangos `items`, `itemsweight` e `itemsmark` deben tener exactamente la misma cantidad de celdas y seguir la misma orientación (filas o columnas).
* El orden de iteración (`GetEnumerator()`) mapea secuencialmente el criterio $i$ de `items` con el peso $i$ de `itemsweight` y la nota $i$ de `itemsmark`.

##### 4. Compatibilidad con Exportación HTML y Visualización
* Para las plataformas destino `email` y `moodlexml`, el comando `AG` convierte la hoja de cálculo del alumno a código HTML estilizado utilizando `SheetToHtml`. La hoja debe estar bien formateada visualmente, ya que este HTML se incluirá directamente en la retroalimentación de Moodle (bloque `<![CDATA[...]]>`) o en el cuerpo del correo electrónico enviando al estudiante.

##### 5. Procesamiento según Plataforma Destino (`-p`)
* **`moodlecsv`:** Lee la celda `mark` de cada rúbrica `{Student.Name}.xlsx` y la mapea con el ID/Mail del alumno en `moodle.csv`.
* **`moodlexml`:** Lee la celda `mark` e inyecta la hoja convertida a HTML en el tag `<feedback>` de `moodle.xml`.
* **`email`:** Renderiza la rúbrica a HTML y la envía vía SMTP al correo del alumno registrado en el CSV.
* **`xlsx`:** Extrae la definición de criterios (`items` y `itemsweight`) de la primera rúbrica válida y compila una matriz resumen consolidada de todo el grupo (`{AssignmentName}.xlsx`) aplicando los estilos corporativos `StylesPackageBN`.

### 5.3 Formato YAML para Preguntas (`QG`)
El nombre del archivo debe seguir el patrón `bloque-tema.yaml` (ejemplo: `poo-colecciones.yaml`), lo cual determina automáticamente la categoría en Moodle XML (`$course$/top/poo/colecciones`).

**Estructura del archivo YAML:**
```yaml
preguntas:
  - enunciado: "¿Cuál es la sintaxis correcta para declarar una lista genérica en C#?"
    respuestas:
      - texto: "<code>List&lt;int&gt; lista = new();</code>"
        correcta: true
      - texto: "<code>ArrayList lista = new List();</code>"
        correcta: false
  - enunciado: "¿Qué características corresponden a las clases abstractas?"
    respuestas:
      - texto: "No se pueden instanciar directamente."
        correcta: true
      - texto: "Pueden contener métodos con o sin implementación."
        correcta: true
      - texto: "Permiten herencia múltiple de clases."
        correcta: false
```

### 5.4 Esquema de Credenciales SMTP (`smtp.credentials.json`)
Al usar `-p email`, `atools` almacena en la carpeta del ejecutable el archivo `smtp.credentials.json` con las contraseñas cifradas en **AES-256**:

```json
{
  "Server": "smtp.gmail.com",
  "Port": 587,
  "User": "profesor@edu.gva.es",
  "Password": "encrypted_base64_string_bytes"
}
```

---

## 6. Estrategia y Suite de Pruebas (`Test`)

El proyecto `Test` utiliza **xUnit** para verificar los 3 comandos principales.

### Configuración del Proyecto Test (`Test.csproj`)
Para evitar que el compilador de C# intente compilar los archivos de código fuente almacenados en los assets de prueba de los alumnos (`Test/assets/tp/...`), `Test.csproj` excluye dichos archivos `.cs` de la compilación y los incluye como recursos estáticos:

```xml
<ItemGroup>
  <Compile Remove="assets\**\*.cs" />
  <None Include="assets\**" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

### Matriz de Pruebas Unitarias (`TestDeUnidad.cs`)
| Método de Test | Comando Probado | Opciones / Parámetros | Propósito de Verificación |
| :--- | :---: | :--- | :--- |
| `TestGenerateRubricas()` | `RG` | `atools rg -v -t -s alumnos.csv -r _rubric.xlsx` | Asignación de rúbricas, normalización y descompresión de entrega. |
| `GenerateMoodleCsvAssessment()` | `AG` | `atools ag -v -s alumnos.csv -p moodlecsv` | Recolección de notas y generación de `moodle.csv`. |
| `GenerateMoodleXmlAssessment()` | `AG` | `atools ag -v -s alumnos.csv -p moodlexml` | Recolección de notas, conversión a HTML y generación de `moodle.xml`. |
| `GenerateMoodleExcelAssessment()`| `AG` | `atools ag -v -s alumnos.csv -p xlsx` | Construcción de resumen general `.xlsx` estilizado. |
| `GenerateQuizBank()` | `QG` | `atools qg -v -t -o testsAules` | Deserialización de YAML y generación de XMLs de Quiz para Moodle. |
| `TestPrevioMostrarResultadosPorAlumno()` | `TP` | `atools tp -v -s alumnos.csv -r _rubric.xlsx` | Verificación de ejecución de pruebas unitarias y rellenado de celdas Apto/No Apto por alumno. |
| `TestGenerateTP()` | `TP` | `atools tp -v -s alumnos.csv -r _rubric.xlsx` | Prueba completa de integración del comando TP utilizando assets en `Test/assets/tp`. |

#### Ejecución de Pruebas
```bash
dotnet test
```
*Estado actual:* **7/7 tests pasaron correctamente.**

---

## 7. Guía de Mantenimiento y Extensiones Futuras

1. **Añadir nuevas plataformas de evaluación en `AG`:**
   - Crear una nueva clase en `ConsoleApp/Commands/AG/AssessmentGeneratorTo<Nombre>.cs`.
   - Registrar el nuevo literal en el enum `AssessmentPlatform.Target`.
   - Implementar la lógica de exportación consumiendo `AssessGeneratorCommon.Collect()`.
2. **Modificar el envoltorio de Excel (`SheetWrapper`):**
   - Garantizar que la propiedad `ExcelPackage.LicenseContext` se mantenga configurada en `LicenseContext.NonCommercial` en `Book.cs`.
3. **Manejo de archivos estáticos en `Test/assets`:**
   - Cualquier archivo de ejemplo C# entregado por alumnos dentro de `Test/assets/` debe mantenerse bajo la directiva `<Compile Remove="assets\**\*.cs" />` en `Test.csproj`.

---
*Fin del Documento de Diseño del Sistema.*
