using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.QRCodeGenerator
{
    /// <summary>
    /// Query options for the QR Code Generator API
    /// </summary>
    public class QRCodeGeneratorQueryOptions
    {
        /// <summary>
        /// The text or data to encode in the QR code. For type=wifi, the network name (SSID) with password and encryption, or a full payload like T:WPA;S:MyNetwork;P:secret;;. For type=vcard, a contact name, vCard property lines (FN:, TEL:, EMAIL:) or a full BEGIN:VCARD card
        /// </summary>
        [JsonProperty("value")]
        public string Value { get; set; }

        /// <summary>
        /// The type of data being encoded. Advanced types (wifi, vcard) are premium.
        /// </summary>
        [JsonProperty("type")]
        public string Type { get; set; }

        /// <summary>
        /// Wi-Fi password when type=wifi and value is the network name
        /// </summary>
        [JsonProperty("password")]
        public string Password { get; set; }

        /// <summary>
        /// Wi-Fi security when type=wifi: WPA (default when a password is given, covers WPA2), WEP, or nopass for an open network
        /// </summary>
        [JsonProperty("encryption")]
        public string Encryption { get; set; }

        /// <summary>
        /// Set true when the Wi-Fi network does not broadcast its name (type=wifi)
        /// </summary>
        [JsonProperty("hidden")]
        public bool? Hidden { get; set; }

        /// <summary>
        /// Output format. Vector formats (svg, webp) are premium. jpg is accepted as jpeg.
        /// </summary>
        [JsonProperty("format")]
        public string Format { get; set; }

        /// <summary>
        /// Size of the QR code in pixels (50-2048)
        /// </summary>
        [JsonProperty("size")]
        public double? Size { get; set; }

        /// <summary>
        /// Margin around the QR code in pixels (0-100)
        /// </summary>
        [JsonProperty("margin")]
        public double? Margin { get; set; }

        /// <summary>
        /// Foreground color as a hex code (e.g., #000000, # optional) or a CSS color name such as black
        /// </summary>
        [JsonProperty("color")]
        public string Color { get; set; }

        /// <summary>
        /// Background color as a hex code (e.g., #ffffff, # optional), a CSS color name, or transparent
        /// </summary>
        [JsonProperty("backgroundColor")]
        public string BackgroundColor { get; set; }

        /// <summary>
        /// Style of QR code dots
        /// </summary>
        [JsonProperty("dotStyle")]
        public string DotStyle { get; set; }

        /// <summary>
        /// Style of corner squares
        /// </summary>
        [JsonProperty("cornerSquareStyle")]
        public string CornerSquareStyle { get; set; }

        /// <summary>
        /// Style of corner dots
        /// </summary>
        [JsonProperty("cornerDotStyle")]
        public string CornerDotStyle { get; set; }

        /// <summary>
        /// Gradient configuration with type (linear, radial) and colorStops array
        /// </summary>
        [JsonProperty("gradient")]
        public object? Gradient { get; set; }

        /// <summary>
        /// URL of logo image to place in center of QR code
        /// </summary>
        [JsonProperty("logo")]
        public string Logo { get; set; }

        /// <summary>
        /// Size of logo relative to QR code (0.1-0.5)
        /// </summary>
        [JsonProperty("logoSize")]
        public double? LogoSize { get; set; }

        /// <summary>
        /// Margin around logo in pixels
        /// </summary>
        [JsonProperty("logoMargin")]
        public double? LogoMargin { get; set; }
    }
}
