using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace ZipTools.Shared.Base
{
    public abstract class FabricationBase
    {
        // Constants for consistency
        public const string FAB_PARAM_NAME = "Fab Material";
        public const string DEFAULT_MATERIAL = "DEFAULT_SYSTEM";

        // This is the "Hook" that 2024/2026 will use to show your Color UI
        protected abstract ElementId GetMaterialFromUser(Document doc, string abbreviation);

        public int ExecuteAssignment(Document doc)
        {
            int updatedCount = 0;

            // 1. Collect everything (Pipe, Duct, and Hangers) in one fast pass
            var categories = new List<BuiltInCategory>
            {
                BuiltInCategory.OST_FabricationPipework,
                BuiltInCategory.OST_FabricationHangers,
                BuiltInCategory.OST_FabricationDuctwork
            };

            var elements = new FilteredElementCollector(doc)
                .WhereElementIsNotElementType()
                .WherePasses(new ElementMulticategoryFilter(categories))
                .ToList();

            // 2. Map existing materials for "Strict" checking
            var allMaterials = new FilteredElementCollector(doc)
                .OfClass(typeof(Material))
                .Cast<Material>()
                .ToDictionary(m => m.Name.ToUpper(), m => m.Id);

            using (Transaction t = new Transaction(doc, "Assign Fabrication Materials"))
            {
                t.Start();

                foreach (Element elem in elements)
                {
                    // Many Revit versions expose FabricationPart with a ServiceAbbreviation property.
                    // To avoid hard dependency on a specific Fabrication assembly/type we access
                    // the property via reflection at runtime.
                    string? abbr = null;

                    var prop = elem.GetType().GetProperty("ServiceAbbreviation");
                    if (prop != null)
                    {
                        abbr = prop.GetValue(elem) as string;
                    }

                    if (string.IsNullOrEmpty(abbr))
                        continue;

                    ElementId targetMatId;
                    string upperAbbr = abbr.ToUpper();

                    // 3. Strict Check
                    if (allMaterials.ContainsKey(upperAbbr))
                    {
                        targetMatId = allMaterials[upperAbbr];
                    }
                    else
                    {
                        // 4. Not found? Call the UI prompt!
                        targetMatId = GetMaterialFromUser(doc, abbr);

                        // Update our local map so we don't ask for the same service twice
                        if (targetMatId != ElementId.InvalidElementId)
                            allMaterials[upperAbbr] = targetMatId;
                    }

                    // 5. Set the Shared Parameter
                    Parameter p = elem.LookupParameter(FAB_PARAM_NAME);
                    if (p != null && !p.IsReadOnly && targetMatId != ElementId.InvalidElementId)
                    {
                        p.Set(targetMatId);
                        updatedCount++;
                    }
                }

                t.Commit();
            }

            return updatedCount;
        }
    }
}