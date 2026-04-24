using System;
using System.Xml.Serialization;

namespace Auth.Descriptor
{
    [Serializable]
    [XmlRoot("param")]
    public class ParamDescriptor
    {
        [XmlAttribute("key")]
        public string Key = null!;
        
        [XmlAttribute("value")]
        public string Value = null!;
    }
}