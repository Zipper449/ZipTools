using System;
using System.Drawing; // System.Drawing is available

// System.Windows.Forms types are only available when the consuming project
// targets a Windows-enabled TFM (e.g., net8.0-windows) and references
// the WinForms assemblies. The helper will be compiled into each
// versioned project via projitems, so those projects must enable
// <UseWindowsForms>true</UseWindowsForms> (already set in versioned csproj).
#if NETFRAMEWORK || NET8_0_WINDOWS || NET8_0
using System.Windows.Forms; // only include when Windows Forms is available
#endif

namespace ZipTools.Helpers
{
    public static class ColorSelectionHelper
    {
        /// <summary>
        /// Prompts the user to select a color using the standard Windows Color Dialog.
        /// </summary>
        /// <param name="serviceName">The name of the service to display in the title (optional).</param>
        /// <returns>The selected System.Drawing.Color, or Color.Empty if cancelled.</returns>
        public static System.Drawing.Color PromptForColor(string serviceName)
        {
            // Using statement ensures the dialog is disposed correctly
            using (ColorDialog colorDialog = new ColorDialog())
            {
                colorDialog.AllowFullOpen = true;
                colorDialog.FullOpen = true;

                // Note: ColorDialog doesn't have a built-in title property in standard WinForms,
                // but we can show a MessageBox before or just launch the dialog.
                // For simplicity, we just launch the dialog.

                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    return colorDialog.Color;
                }
            }

            return System.Drawing.Color.Empty;
        }
    }
}

