using Autodesk.Revit.DB; // Add this so it knows what a Document is!

namespace ZipTools.Shared.Interfaces
{
    public interface IFabricationService
    {
        // Add 'Document doc' here!
        void AssignMaterialsByService(Document doc);

        int ElementsUpdatedCount { get; }
    }
}