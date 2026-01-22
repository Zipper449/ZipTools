using System;
using ZipTools.Shared.Interfaces;

namespace ZipTools.Shared.Factories
{
    public static class ServiceFactory
    {
        // This is the variable that will hold our "Worker"
        private static IFabricationService _fabService;

        // This is the method the 2024/2025/2026 projects will call to "Introduce" themselves
        public static void RegisterFabricationService(IFabricationService service)
        {
            _fabService = service;
        }

        // This is what your Ribbon Buttons will call to get the work done
        public static IFabricationService GetFabricationService()
        {
            if (_fabService == null)
                throw new Exception("No Fabrication Service has been registered!");

            return _fabService;
        }
    }
}