using ZenStates.Core;

namespace ZenTimings.Common
{
    internal sealed class CpuSingleton
    {
        private static Cpu instance = null;
        private CpuSingleton() { }
        public static InitProgressHandler InitProgress { get; set; }

        /// <summary>
        /// Passed to <see cref="CoreOptions.VerboseProgress"/>: whether the core reports each of its initialization stages
        /// to <see cref="InitProgress"/>. Off; set to true to show them on the splash screen again.
        /// </summary>
        public static bool VerboseProgress { get; set; } = false;

        /// <summary>
        /// Passed to <see cref="CoreOptions.LoadInpOutDriver"/>: whether the core loads the InpOut driver. Set before the
        /// first access to <see cref="Instance"/>.
        /// </summary>
        public static bool LoadInpOutDriver { get; set; } = true;

        /// <summary>
        /// Passed to <see cref="CoreOptions.MeasureMemoryBclk"/>: the BCLK measurement, which also allows the core to map the
        /// PCI configuration space through InpOut. Off by default. Set before the first access to <see cref="Instance"/>.
        /// </summary>
        public static bool MeasureMemoryBclk { get; set; } = false;

        /// <summary>The core when it has been created, null otherwise; never creates it.</summary>
        public static Cpu Existing => instance;

        public static Cpu Instance
        {
            get
            {
                if (instance == null)
                    instance = new Cpu(new CoreOptions { InitProgress = InitProgress, VerboseProgress = VerboseProgress, LoadInpOutDriver = LoadInpOutDriver, MeasureMemoryBclk = MeasureMemoryBclk });

                return instance;
            }
        }
    }
}
