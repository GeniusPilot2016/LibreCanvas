// LibreCanvas - The AI-enabled simple image editor for everyone, born as a school project by GeniusPilot2016
// Copyright (C) 2025 GeniusPilot2016
//
// This program is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program. If not, see <https://www.gnu.org/licenses/>.

using System.Diagnostics;

namespace Carpathia
{
    public static class Logger
    {
        // Logger class to handle logging messages to console and file that I implemented after Gemini Nano Banana is released, that after nearly abandoning the project for 4 months I decided to continue working on it (but I'm struggling to continue the project due to decision of my teacher to not exhibit the projects in the exhibition, so I don't have much motivation to continue working on it, but I'll try my best to continue working on it and finish it as soon as possible)
        // Also, I'm so sad when I see my program because of decision of my teacher and I want to exhibit it, even in the school's end of year exhibition in dream at night and it doesn't matter it's on dream or real life.

        static String LogText;
        static Logger()
        {
            LogText += "  _      _ _               _____                          \r\n" +
                " | |    (_) |             / ____|                         \r\n" +
                " | |     _| |__  _ __ ___| |     __ _ _ ____   ____ _ ___ \r\n" +
                " | |    | | '_ \\| '__/ _ \\ |    / _` | '_ \\ \\ / / _` / __|\r\n" +
                " | |____| | |_) | | |  __/ |___| (_| | | | \\ V / (_| \\__ \\\r\n" +
                " |______|_|_.__/|_|  \\___|\\_____\\__,_|_| |_|\\_/ \\__,_|___/\r\n" +
                "                                                          \r\n" +
                "                                                          ";
            LogText += "\nNew Dimension of Digital Art \r\n";
            LogText += "\nhttps://github.com/GeniusPilot2016/LibreCanvas \r\n\n";
            LogText += $"LibreCanvas Version {GetInformations.GetVersionAndStatus().version} {GetInformations.GetVersionAndStatus().status}\r\n";
            // Do not persist machine/system inventory in production logs.
            string[] funFacts = new string[]
            {
                "The first digital image editor, 'Paint', was released with Windows 1.0 in 1985.",
                "Photoshop was originally called 'Display' and created by two brothers.",
                "The PNG image format was developed as a free alternative to GIF in 1996.",
                "Layers were first introduced in Photoshop 3.0 in 1994.",
                "GIMP stands for 'GNU Image Manipulation Program'.",
                "The term 'photoshopping' is now used as a verb for editing images.",
                "Some image editors can handle gigapixel images with billions of pixels.",
                "Early image editing was done on mainframe computers.",
                "Many image editors support scripting to automate tasks.",
                "The first color photo ever edited digitally was in 1957.",
                "AI-powered image editing tools are becoming increasingly popular.",
                "The TIFF format supports multiple layers and pages.",
                "The BMP file format was developed by Microsoft and IBM in the early 1990s.",
                "The first version of Adobe Photoshop was released in 1990.",
                "The GIF format supports animation and was introduced by CompuServe in 1987.",
                "The JPEG format was created by the Joint Photographic Experts Group in 1992.",
                "The RAW image format is used by many professional photographers for its high quality and flexibility.",
                "The first version of GIMP was released in 1996 as a free and open-source alternative to Photoshop.",
                "The PNG format supports transparency and was created as a replacement for GIF in 1996.",
                "The first version of Paint.NET was released in 2004 as a free image editor for Windows.",
                "The first version of Krita was released in 2005 as a free and open-source image editor for digital painting.",
                "In 2018, Adobe introduced AI-powered features in Photoshop, such as 'Select Subject' and 'Content-Aware Fill'.",
                "The first version of Affinity Photo was released in 2015 as a professional image editor for macOS and Windows.",
                "Generative Fill and similar AI image editing tools have revolutionized the way images are edited, allowing for more complex and realistic edits with less effort.",
                "The use of AI in image editing has raised ethical concerns about the authenticity and manipulation of images.",
                "Gemini Nano Banana is an AI model developed by Google DeepMind, known for its advanced capabilities in natural language processing and understanding.",
                "The integration of AI models like Gemini Nano Banana into image editing software has opened up new possibilities for creative expression and efficiency in the digital art world.",
                "The development of AI-powered image editing tools has led to a shift in the skill set required for digital artists, emphasizing creativity and conceptual thinking over technical proficiency.",
                "The rise of AI in image editing has sparked debates about the future of traditional artistic skills and the role of human creativity in the digital age.",
                "As AI continues to advance, the collaboration between human artists and AI tools is expected to become more seamless, leading to new forms of artistic expression and innovation in the field of digital art.",
                "The use of AI in image editing has also raised questions about copyright and intellectual property, as AI-generated content may challenge traditional notions of authorship and ownership.",
                "The integration of AI models like Gemini Nano Banana into image editing software has the potential to democratize access to advanced creative tools, enabling a wider range of individuals to engage in digital art and design.",
            };
            int funFactIndex = new Random().Next(funFacts.Length);
            LogText += $"\r\nFun Fact: {funFacts[funFactIndex]}\r\n {GetInformations.getSystemInfo()}\r\n";
            Debug.WriteLine(LogText);
            WriteLogToFile(LogText.TrimEnd());
        }
        public enum LogTypes
        {
            Info,
            Warning,
            Error
        }
        public static void Log(string message, LogTypes logTypes)
        {
            string LoggingType;
            switch (logTypes)
            {
                case LogTypes.Info:
                    LoggingType = "Info";
                    break;
                case LogTypes.Warning:
                    LoggingType = "Warning";
                    break;
                case LogTypes.Error:
                    LoggingType = "Error";
                    break;
                default:
                    LoggingType = "Info";
                    break;
            }
            string safeMessage = Sanitize(message);
            string logMessage = $"[{DateTime.Now:HH:mm:ss}] - [{LoggingType}] {safeMessage}";
            LogText += logMessage + "\r\n";
            WriteLogToFile(LogText);
            Debug.WriteLine(logMessage);
        }

        private static string Sanitize(string message)
        {
            if (string.IsNullOrEmpty(message)) return string.Empty;
            // Keep logs diagnostic, not a store for prompts, URLs, tokens or local paths.
            message = System.Text.RegularExpressions.Regex.Replace(message, @"https?://\S+", "[URL REDACTED]", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            message = System.Text.RegularExpressions.Regex.Replace(message, @"(?i)(api[_-]?key|authorization|token|secret)\s*[:=]\s*\S+", "$1=[REDACTED]");
            message = System.Text.RegularExpressions.Regex.Replace(message, @"[A-Za-z]:\\[^\r\n]+", "[LOCAL PATH REDACTED]");
            return message.Length > 2000 ? message[..2000] + "…" : message;
        }

        private static void WriteLogToFile(string content)
        {
            try
            {
                using (FileStream fs = new FileStream("DebugLog.txt", FileMode.OpenOrCreate, FileAccess.Write, FileShare.ReadWrite))
                {
                    using (StreamWriter writer = new StreamWriter(fs))
                    {
                        writer.Write(content);
                    }
                }
            }
            catch (IOException ex)
            {
                Debug.WriteLine($"File access error: {ex.Message}");
            }
        }
    }
}
