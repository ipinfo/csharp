using System.Text.Json.Serialization;

namespace IPinfo.Models
{
    public class IPResponseMax
    {
        [JsonInclude]
        public string IP { get; internal set; }

        [JsonInclude]
        public string Hostname { get; private set; }

        [JsonInclude]
        public bool Bogon { get; internal set; }

        [JsonInclude]
        public GeoPlus Geo { get; private set; }

        [JsonPropertyName("as")]
        [JsonInclude]
        public ASPlus As { get; private set; }

        [JsonInclude]
        public MobilePlus Mobile { get; private set; }

        [JsonInclude]
        public AnonymousMax Anonymous { get; private set; }

        [JsonPropertyName("is_anonymous")]
        [JsonInclude]
        public bool IsAnonymous { get; private set; }

        [JsonPropertyName("is_anycast")]
        [JsonInclude]
        public bool IsAnycast { get; private set; }

        [JsonPropertyName("is_hosting")]
        [JsonInclude]
        public bool IsHosting { get; private set; }

        [JsonPropertyName("is_mobile")]
        [JsonInclude]
        public bool IsMobile { get; private set; }

        [JsonPropertyName("is_satellite")]
        [JsonInclude]
        public bool IsSatellite { get; private set; }

        [JsonInclude]
        public Abuse Abuse { get; private set; }

        [JsonInclude]
        public Company Company { get; private set; }

        [JsonInclude]
        public Privacy Privacy { get; private set; }

        [JsonInclude]
        public DomainsList Domains { get; private set; }
    }

    public class AnonymousMax
    {
        [JsonPropertyName("is_proxy")]
        [JsonInclude]
        public bool IsProxy { get; private set; }

        [JsonPropertyName("is_relay")]
        [JsonInclude]
        public bool IsRelay { get; private set; }

        [JsonPropertyName("is_tor")]
        [JsonInclude]
        public bool IsTor { get; private set; }

        [JsonPropertyName("is_vpn")]
        [JsonInclude]
        public bool IsVpn { get; private set; }

        [JsonPropertyName("is_res_proxy")]
        [JsonInclude]
        public bool IsResProxy { get; private set; }

        [JsonInclude]
        public string Name { get; private set; }

        [JsonPropertyName("last_seen")]
        [JsonInclude]
        public string LastSeen { get; private set; }

        [JsonPropertyName("percent_days_seen")]
        [JsonInclude]
        public int? PercentDaysSeen { get; private set; }
    }
}
