using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace DansDevTools.Configuration.Internal
{
    [DataContract]
    public class ConfigUpdateNotification
    {
        [DataMember(Name = "should_update_client_config", IsRequired = true)]
        public bool ShouldUpdateClientConfig { get; init; } = true;
    }
}
