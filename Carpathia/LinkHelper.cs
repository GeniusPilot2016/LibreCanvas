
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

namespace Carpathia
{
    public class LinkHelper
    {
        /// <summary>
        /// This method attempts to open a specified URL in the user's default web browser. It checks if the URL is not null or empty before trying to open it. If an error occurs during this process, such as an invalid URL or an issue with the default browser, it logs the error and displays a message box to inform the user of the failure.
        /// </summary>
        /// <param name="url"></param>
        public static void OpenLink(string url, Form form = null)
        {
            if (!string.IsNullOrWhiteSpace(url) &&
                Uri.TryCreate(url, UriKind.Absolute, out Uri? uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    Logger.Log($"Failed to open the link: {ex.Message}", Logger.LogTypes.Error);
                    MessageForm.Show(form, "Failed to open the link. Please check your default browser settings.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
