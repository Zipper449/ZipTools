using Autodesk.Revit.UI;

namespace ZipTools._2026
{
    // Ensure the interface is explicitly on THIS class
    public class FabricationService2026 : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            // Call your shared logic here
            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application) => Result.Succeeded;
    }
}