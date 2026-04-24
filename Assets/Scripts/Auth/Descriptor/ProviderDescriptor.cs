using System;
using System.Xml.Serialization;
using Auth.Model.Results;

namespace Auth.Descriptor
{
    [XmlRoot("provider")]
    [Serializable]
    public class ProviderDescriptor
    {
        [XmlAttribute("providerType")]
        public ProviderType ProviderType ;

        [XmlElement("param")]
        public ParamDescriptor[] ParamDescriptors = null!;
    }
}