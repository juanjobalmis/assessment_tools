namespace Test;

using System.Net;
using AssessmentTools.Commands;

public class TestDeUnidad
{
    #region TESTS RUBRICAS
    [Fact]
    public void TestGenerateRubricas()
    {
        Preparacion.PreparaTestRubricas();
        // atools rg -v -t -s alumnosRG.csv -r _rubric.xlsx
        RubricGeneratorOptions options = new(new string[]
        {
            "rg",
            "-v",
            "-t", // Test
            "-s",
            "alumnos.csv",
            "-r",
            "_rubric.xlsx"
        });

        RubricGenerator.Generate(options);
    }
    #endregion

    #region TESTS ASSESSMENTS
    [Fact]
    public void GenerateMoodleCsvAssessment()
    {
       Preparacion.PreparaTestAsessment();
        // atools ag -v -s alumnosAG.csv -p moodlecsv
        AssessmentGeneratorOptions options = new(new string[]
        {
            "ag",
            "-v",
            "-s",
            "../alumnos.csv",
            "-p",
            "moodlecsv"
        });

        AssessmentGenerator.Generate(options);
    }
    
    [Fact]
    public void GenerateMoodleXmlAssessment()
    {
        Preparacion.PreparaTestAsessment();
        // atools ag -v -s alumnosAG.csv -p moodlexml
        AssessmentGeneratorOptions options = new(new string[]
        {
            "ag",
            "-v",
            "-s",
            "../alumnos.csv",
            "-p",
            "moodlexml"
        });

        AssessmentGenerator.Generate(options);
    }

    [Fact]
    public void GenerateMoodleExcelAssessment()
    {
        Preparacion.PreparaTestAsessment();
        // atools ag -v -s alumnosAG.csv -p xlsx
        AssessmentGeneratorOptions options = new(new string[]
        {
            "ag",
            "-v",
            "-s",
            "../alumnos.csv",
            "-p",
            "xlsx"
        });

        AssessmentGenerator.Generate(options);
    }
    #endregion

    #region TESTS QUIZ
    [Fact]
    public void GenerateQuizBank()
    {
        Preparacion.PreparaTestQuiz();
        // atools qg -v -t -o testsAules
        QuizGeneratorOptions options = new(new string[]
        {
            "qg",
            "-v",
            "-t",
            "-o",
            "testsAules"
        });

        QuizGenerator.Generate(options);
    }
    #endregion

    #region TESTS TP
    [Fact]
    public void TestGenerateTP()
    {
        Preparacion.PreparaTestTP();
        TestProcessorOptions options = new(new string[]
        {
            "tp",
            "-v",
            "-s",
            "../alumnos.csv",
            "-r",
            "_rubric.xlsx"
        });

        TestProcessor.Generate(options);

        // Mostrar resultados leídos de las hojas de cálculo generadas por alumno
        string[] rubricFiles = Directory.GetFiles(Directory.GetCurrentDirectory(), "*.xlsx");
        Console.WriteLine("\n=======================================================");
        Console.WriteLine("RESULTADOS DE LOS TEST POR ALUMNO EN LAS HOJAS DE CÁLCULO");
        Console.WriteLine("=======================================================");
        
        foreach (string rubricFile in rubricFiles)
        {
            string fileName = Path.GetFileName(rubricFile);
            if (fileName.StartsWith("_") || fileName.Equals("tp.xlsx", StringComparison.OrdinalIgnoreCase))
                continue;

            Console.WriteLine($"\nAlumno: {Path.GetFileNameWithoutExtension(fileName)}");
            using (SheetWrapper.Book book = new SheetWrapper.Book(rubricFile, true))
            {
                SheetWrapper.Sheet sheet = book.MainSheet;
                using SheetWrapper.CellRange itemsRange = sheet["items"];
                int countConResultados = 0;

                foreach (SheetWrapper.CellRange itemCell in itemsRange)
                {
                    int row = itemCell.Address.Row;
                    string itemText = itemCell.Text.Trim();
                    if (string.IsNullOrEmpty(itemText) || itemText.Equals("No Apto", StringComparison.OrdinalIgnoreCase))
                        continue;

                    string aptoVal = sheet[row, 5].Text.Trim();
                    string noAptoVal = sheet[row, 6].Text.Trim();
                    string resultado = !string.IsNullOrEmpty(aptoVal) ? $"[APTO] {aptoVal}" :
                                      !string.IsNullOrEmpty(noAptoVal) ? $"[NO APTO] {noAptoVal}" : "[SIN RESULTADO]";

                    if (!string.IsNullOrEmpty(aptoVal) || !string.IsNullOrEmpty(noAptoVal))
                        countConResultados++;

                    Console.WriteLine($"  - {itemText}: {resultado}");
                }
                Assert.True(countConResultados > 0, $"El alumno {fileName} no contiene resultados en su hoja de cálculo.");
            }
        }
        Console.WriteLine("=======================================================\n");
    }
    #endregion
}