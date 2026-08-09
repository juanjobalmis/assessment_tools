using System;
using System.Collections.Generic;
using System.IO;

namespace AssessmentTools.Commands
{
    public class TestProcessorOptions : CommandOptions
    {
        [Flags]
        private enum ForcedOption : ushort
        {
            rubricTemplateFile = 0x0001,
            studentNamesFile = 0x0002
        }
        protected override List<string> ForcedOptionsNotIntroduced => ForcedOptionsNotInMask(typeof(ForcedOption));

        public const string COMMAND = "TP";
        public const string COMMAND_EXTENDED = "TEST_PROCESSOR";
        protected override string Command => COMMAND;
        protected override string CommandExtended => COMMAND_EXTENDED;

        public string RubricTemplate { get; private set; }
        public string TemplateExtension { get; private set; }
        public bool NormalizedName { get; private set; }
        public bool IsThereStudentNamesFile => StudentNamesFile != null;

        public TestProcessorOptions(string[] mainArguments) : base(mainArguments)
        {
        }

        private void SetRubricFile(List<string> options, ref int optionIndex)
        {
            string option = options[optionIndex++];
            RubricTemplate = options[optionIndex];

            if (RubricTemplate[0] == '-')
                throw new CommandManager.CommandException($"After {option} option, you have to specify a valid rubric file.", this);
            if (!File.Exists(RubricTemplate))
                throw new CommandManager.CommandException($"The rubric file {RubricTemplate} does not exist.", this);

            TemplateExtension = Path.HasExtension(RubricTemplate) ? Path.GetExtension(RubricTemplate) : "";
            TemplateExtension = NormalizedName ? TemplateExtension.ToUpper() : TemplateExtension;
        }

        protected override void CheckOption(List<string> options, ref int optionIndex)
        {
            switch (options[optionIndex])
            {
                case "--verbose":
                case "-v":
                    Verbose = true;
                    break;
                case "--test":
                case "-t":
                    Test = true;
                    break;
                case "--normalized":
                case "-n":
                    NormalizedName = true;
                    break;
                case "--studentNamesFile":
                case "-s":
                    SetStudentNamesFile(options, ref optionIndex);
                    ForcedOptionsSetMask |= (ushort)ForcedOption.studentNamesFile;
                    break;
                case "--rubricTemplateFile":
                case "-r":
                    SetRubricFile(options, ref optionIndex);
                    ForcedOptionsSetMask |= (ushort)ForcedOption.rubricTemplateFile;
                    break;
                default:
                    throw new CommandManager.CommandException($"Option {options[optionIndex]} is not valid.", this);
            }
        }

        public override string Help(string program)
        {
            return
                base.Help(program) +
                $"\t<options>\n" +
                $"{CommonHelp()[CommonHelpOption.Verbose]}\n" +
                $"{CommonHelp()[CommonHelpOption.Test]}\n" +
                $"{CommonHelp()[CommonHelpOption.StudentNamesFile]}\n" +
                $"\t\t-n (--normalized):\n" +
                $"\t\t\t * Normalize folder names.\n" +
                $"\t\t-r (--rubricTemplateFile) <rubricTemplateFile>:\n" +
                $"\t\t\t * To specify the file name with the assessment rubric template.\n\n" +
                $"\n\n\nExample: {program} {Command} -v -s alumnos.csv -r _rubric.xlsx\n";
        }
    }
}
