using System;

namespace cTabWebApp
{
    public class MissionMessage : RecordableMessageBase
    {
        public string WorldName { get; set; }
        public double Size { get; set; }
        public DateTime Date { get; set; }
        public int CtabFeatureLevel { get; set; }
        public int IrlFeatureLevel { get; set; }
    }
}