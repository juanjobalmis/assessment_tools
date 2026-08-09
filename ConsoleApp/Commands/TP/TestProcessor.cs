using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using AssessmentTools.Data;
using SheetWrapper;

namespace AssessmentTools.Commands
{
    public static class TestProcessor
    {
        private static string RemoveAccentuationSymbols(this string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }
            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }

        private static string NormalizeFolderName(this string name)
        {
            string nameNormalized = name.RemoveAccentuationSymbols().ToUpper();
            int inicio = nameNormalized.LastIndexOf('_');
            nameNormalized = (inicio >= 1) ? nameNormalized.Remove(inicio, nameNormalized.Length - inicio) : nameNormalized;
            return nameNormalized.Replace("_", " ");
        }

        private static string NormalizeAliasName(this string name) => name.RemoveAccentuationSymbols().ToUpper();

        private static void RenameFolder(string f1, string f2)
        {
            try
            {
                string swapF = $"{f1}_TEMP_";
                Directory.Move(f1, swapF);
                Directory.Move(swapF, f2);
            }
            catch (Exception e)
            {
                throw new GeneratorException($"Impossible to rename {f1} to {f2}", e);
            }
        }

        private static List<string> NormalizeFolderNames(List<string> folders, bool verbose = false)
        {
            List<string> renamedFolders = new();
            folders.ForEach(f =>
            {
                string target = Path.Combine(Path.GetDirectoryName(f), Path.GetFileName(f).NormalizeFolderName());
                renamedFolders.Add(target);
                string log;
                if (f != target)
                {
                    log = $"Renaming {Path.GetFileName(f)} to normalized name {Path.GetFileName(target)}.";
                    RenameFolder(f, target);
                }
                else
                    log = $"{Path.GetFileName(f)} is already normalized.";

                if (verbose)
                    Console.WriteLine(log);
            });
            return renamedFolders;
        }

        private static void RenameFoldersWithStudentNamesAsociation(Dictionary<string, string> studetNameToFolderAsociation, bool verbose = false)
        {
            foreach (var asociation in studetNameToFolderAsociation)
            {
                string namedFolder = asociation.Key;
                string deliveredFolder = asociation.Value;

                if (Path.GetDirectoryName(namedFolder) != Path.GetDirectoryName(deliveredFolder))
                    throw new GeneratorException("Delivered and new student named folder must be in the same path.");

                string log;
                if (deliveredFolder != namedFolder)
                {
                    log = $"Renaming {Path.GetFileName(deliveredFolder)} to student name {Path.GetFileName(namedFolder)}.";
                    RenameFolder(deliveredFolder, namedFolder);
                }
                else
                    log = $"Delivered folder {Path.GetFileName(deliveredFolder)} is OK !! (Matched with a student name)";

                if (verbose)
                    Console.WriteLine(log);
            }
        }

        private static void DeflatingFoldersContent(List<string> folders, bool verbose = false)
        {
            folders.ForEach(folder =>
            {
                string[] compressedFiles = Directory.GetFiles(folder, "*.zip", SearchOption.TopDirectoryOnly);
                foreach (var file in compressedFiles)
                {
                    try
                    {
                        if (verbose)
                            Console.WriteLine($"Extracting {file} into {folder}");
                        ZipFile.ExtractToDirectory(file, folder);
                        if (verbose)
                            Console.WriteLine($"Successfully extracted, deleting {file} ...");
                        File.Delete(file);
                    }
                    catch (Exception e)
                    {
                        if (verbose)
                            Console.WriteLine($"\tError extracting {file}: {e.Message}");
                    }
                }
            });
        }

        private static bool IsFolderInStudentNameOrAliasSubstring(string folder, List<string> aliasesForAStudent)
        {
            string name = Path.GetFileName(folder).ToUpper();
            return aliasesForAStudent.Select(alias => alias.NormalizeAliasName())
                                     .Where(alias => alias != "" && name.IndexOf(alias) >= 0)
                                     .Count() > 0;
        }

        private static bool IsFolderInStudentNameOrAliasHeuristic(string folder, List<string> aliasesForAStudent)
        {
            List<string> wordsInFolder = new List<string>(Path.GetFileName(folder).Split(" ,;_-.".ToCharArray(), StringSplitOptions.RemoveEmptyEntries));
            bool match = wordsInFolder.Count < 1;
            if (!match)
                match = wordsInFolder.FindIndex(w => IsFolderInStudentNameOrAliasSubstring(w, aliasesForAStudent)) >= 0;
            return match;
        }

        private static Dictionary<string, string> NamedToDeliveredFolderAsociation(
            Dictionary<string, List<string>> studentNamesWithAlias,
            List<string> deliveredFolders,
            bool testing = false)
        {
            Dictionary<string, string> namedToDeliveredFolderAsociation = new Dictionary<string, string>();
            foreach (var deliveredFolder in deliveredFolders)
            {
                string deliveredFolderWithOutAccents = Path.Combine(
                    Path.GetDirectoryName(deliveredFolder),
                    Path.GetFileName(deliveredFolder).NormalizeFolderName());
                var proposedNames = studentNamesWithAlias.Where(nameWithAlias => IsFolderInStudentNameOrAliasSubstring(deliveredFolderWithOutAccents, nameWithAlias.Value))
                                                         .Select(nameWithAlias => nameWithAlias.Key).ToList();
                if (proposedNames.Count == 0)
                    proposedNames = studentNamesWithAlias.Where(nameWithAlias => IsFolderInStudentNameOrAliasHeuristic(deliveredFolderWithOutAccents, nameWithAlias.Value))
                                                         .Select(nameWithAlias => nameWithAlias.Key).ToList();
                if (proposedNames.Count > 0)
                {
                    string name = proposedNames[0].ToUpper();
                    string namedFolder = Path.Combine(Path.GetDirectoryName(deliveredFolder), name);
                    if (!namedToDeliveredFolderAsociation.ContainsKey(namedFolder))
                        namedToDeliveredFolderAsociation.Add(namedFolder, deliveredFolder);
                }
            }
            return namedToDeliveredFolderAsociation;
        }

        private static List<string> RemoveFoldersNotInValidFolders(List<string> validFolders, bool testing = false)
        {
            List<string> folders = new List<string>(Directory.GetDirectories(Directory.GetCurrentDirectory()));
            int i = 0;
            while (i < folders.Count)
            {
                if (validFolders.FindIndex(ftk => folders[i].ToUpper().IndexOf(ftk.ToUpper()) >= 0) < 0)
                {
                    folders.RemoveAt(i);
                }
                else i++;
            }
            return folders;
        }

        private record TestExecutionResult(bool Compiled, int TotalTests, int PassedTests, string ErrorMessage);

        private static TestExecutionResult RunUnitTestProject(string csprojPath, bool verbose = false)
        {
            string tempResultsDir = Path.Combine(Path.GetTempPath(), "atools_tp_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempResultsDir);

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "dotnet",
                    Arguments = $"test \"{csprojPath}\" --logger \"trx;LogFileName=results.trx\" --results-directory \"{tempResultsDir}\"",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using Process process = new Process { StartInfo = psi };
                StringBuilder stdout = new StringBuilder();
                StringBuilder stderr = new StringBuilder();

                process.OutputDataReceived += (s, e) => { if (e.Data != null) stdout.AppendLine(e.Data); };
                process.ErrorDataReceived += (s, e) => { if (e.Data != null) stderr.AppendLine(e.Data); };

                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
                process.WaitForExit();

                string trxFile = Path.Combine(tempResultsDir, "results.trx");
                if (File.Exists(trxFile))
                {
                    XDocument doc = XDocument.Load(trxFile);
                    XNamespace ns = doc.Root.Name.Namespace;
                    var counters = doc.Descendants(ns + "Counters").FirstOrDefault();
                    if (counters != null)
                    {
                        int total = int.Parse(counters.Attribute("total")?.Value ?? "0");
                        int passed = int.Parse(counters.Attribute("passed")?.Value ?? "0");
                        return new TestExecutionResult(true, total, passed, null);
                    }
                    else
                    {
                        var results = doc.Descendants(ns + "UnitTestResult").ToList();
                        int total = results.Count;
                        int passed = results.Count(r => r.Attribute("outcome")?.Value == "Passed");
                        return new TestExecutionResult(true, total, passed, null);
                    }
                }

                // If TRX file does not exist, check compilation errors
                string outputText = stdout.ToString() + "\n" + stderr.ToString();
                string[] lines = outputText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                var errorLines = lines.Where(l => l.Contains(": error ") || l.Contains("error CS")).ToList();
                string errorMsg;
                if (errorLines.Count > 0)
                {
                    errorMsg = string.Join("; ", errorLines);
                }
                else
                {
                    errorMsg = lines.FirstOrDefault(l => l.Contains("FAILED") || l.Contains("Error")) ?? "Error al compilar el proyecto";
                }

                return new TestExecutionResult(false, 0, 0, errorMsg);
            }
            catch (Exception ex)
            {
                return new TestExecutionResult(false, 0, 0, ex.Message);
            }
            finally
            {
                if (Directory.Exists(tempResultsDir))
                {
                    try { Directory.Delete(tempResultsDir, true); } catch { }
                }
            }
        }

        private static string FindTestProjectForExercise(string studentFolder, int exerciseIndex)
        {
            var csprojFiles = Directory.GetFiles(studentFolder, "*.csproj", SearchOption.AllDirectories);
            foreach (var csproj in csprojFiles)
            {
                string fileName = Path.GetFileName(csproj);
                string dirName = Path.GetFileName(Path.GetDirectoryName(csproj));

                if (fileName.EndsWith(".tests.csproj", StringComparison.OrdinalIgnoreCase) || dirName.EndsWith(".tests", StringComparison.OrdinalIgnoreCase))
                {
                    Match mFile = Regex.Match(fileName, @"ejercicio(\d+)", RegexOptions.IgnoreCase);
                    if (!mFile.Success)
                        mFile = Regex.Match(fileName, @"(\d+)", RegexOptions.IgnoreCase);

                    Match mDir = Regex.Match(dirName, @"ejercicio(\d+)", RegexOptions.IgnoreCase);
                    if (!mDir.Success)
                        mDir = Regex.Match(dirName, @"(\d+)", RegexOptions.IgnoreCase);

                    if (mFile.Success && int.TryParse(mFile.Groups[1].Value, out int idxFile) && idxFile == exerciseIndex)
                        return csproj;

                    if (mDir.Success && int.TryParse(mDir.Groups[1].Value, out int idxDir) && idxDir == exerciseIndex)
                        return csproj;
                }
            }
            return null;
        }

        public static void Generate(TestProcessorOptions options)
        {
            if (options == null)
                throw new ArgumentNullException(nameof(options), "TestProcessorOptions needs to be instantiated.");

            List<string> deliveredFolders = new List<string>(Directory.GetDirectories(Directory.GetCurrentDirectory()));
            if (deliveredFolders.Count == 0)
                throw new GeneratorException($"No sub-folders found in {Directory.GetCurrentDirectory()}");

            List<string> namedFolders;
            if (options.IsThereStudentNamesFile)
            {
                Dictionary<string, string> namedToDeliveredFolderAsociation = NamedToDeliveredFolderAsociation(
                    StudentsData.NamesWithAlias(options.StudentNamesFile),
                    deliveredFolders,
                    options.Test);
                RenameFoldersWithStudentNamesAsociation(namedToDeliveredFolderAsociation, options.Verbose);
                namedFolders = RemoveFoldersNotInValidFolders(namedToDeliveredFolderAsociation.Keys.ToList(), options.Test);
            }
            else
            {
                namedFolders = NormalizeFolderNames(deliveredFolders, options.Verbose);
            }

            DeflatingFoldersContent(namedFolders, options.Verbose);

            // Read rubric template to find criteria items and structure
            List<int> itemRows = new List<int>();
            int aptoCol = 5;   // Column E default
            int noAptoCol = 6; // Column F default

            using (Book templateBook = new Book(options.RubricTemplate, true))
            {
                Sheet sheet = templateBook.MainSheet;
                using CellRange itemsRange = sheet["items"];
                foreach (CellRange itemCell in itemsRange)
                {
                    string text = itemCell.Text.Trim();
                    if (!string.IsNullOrEmpty(text) && !text.Equals("No Apto", StringComparison.OrdinalIgnoreCase))
                    {
                        itemRows.Add(itemCell.Address.Row);
                    }
                }

                if (itemRows.Count > 0)
                {
                    int firstRow = itemRows.First();
                    for (int r = Math.Max(1, firstRow - 3); r < firstRow; r++)
                    {
                        for (int col = 1; col <= 10; col++)
                        {
                            string text = sheet[r, col].Text.Trim().ToUpper();
                            if (text == "APTO")
                                aptoCol = col;
                            else if (text == "NO APTO" && col > 2)
                                noAptoCol = col;
                        }
                    }
                }
            }

            int numItems = itemRows.Count;

            // Process each student folder
            foreach (var studentFolder in namedFolders)
            {
                string folderName = Path.GetFileName(studentFolder);
                string studentRubricPath = $"{folderName}{options.TemplateExtension}";

                if (options.Verbose)
                    Console.WriteLine($"Processing tests for student {folderName} ...");

                File.Copy(options.RubricTemplate, studentRubricPath, true);

                using (Book studentBook = new Book(studentRubricPath, true))
                {
                    Sheet sheet = studentBook.MainSheet;

                    for (int i = 0; i < numItems; i++)
                    {
                        int exerciseNum = i + 1;
                        int row = itemRows[i];

                        string testCsproj = FindTestProjectForExercise(studentFolder, exerciseNum);
                        if (testCsproj != null)
                        {
                            if (options.Verbose)
                                Console.WriteLine($"\tExecuting tests for exercise {exerciseNum}: {Path.GetFileName(testCsproj)}");

                            TestExecutionResult result = RunUnitTestProject(testCsproj, options.Verbose);

                            if (result.Compiled)
                            {
                                string resultText = $"{result.PassedTests} de {result.TotalTests}";
                                double half = result.TotalTests / 2.0;

                                if (result.PassedTests >= half)
                                {
                                    sheet[row, aptoCol].LoadSingleData(resultText, null);
                                    sheet[row, noAptoCol].LoadSingleData<string>(null, null);
                                }
                                else
                                {
                                    sheet[row, noAptoCol].LoadSingleData(resultText, null);
                                    sheet[row, aptoCol].LoadSingleData<string>(null, null);
                                }
                            }
                            else
                            {
                                string errorText = "Errores de compilación";
                                sheet[row, noAptoCol].LoadSingleData(errorText, null);
                                sheet[row, aptoCol].LoadSingleData<string>(null, null);
                            }
                        }
                    }

                    studentBook.Calculate();
                    studentBook.Save();
                }
            }

            // Perform final Assessment Report equivalent to AG
            if (options.IsThereStudentNamesFile)
            {
                AssessmentGeneratorOptions agOptions = new AssessmentGeneratorOptions(new string[]
                {
                    "ag",
                    "-v",
                    "-s",
                    options.StudentNamesFile,
                    "-p",
                    "xlsx"
                });

                AssessmentGenerator.Generate(agOptions);
            }

            Console.WriteLine("Test processing and rubric generation successfully completed.");
        }
    }
}
