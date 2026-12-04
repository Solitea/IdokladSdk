namespace IdokladSdk.Models.Attachment
{
    /// <summary>
    /// DocumentAttachmentInfo.
    /// </summary>
    public class DocumentAttachmentInfo
    {
        /// <summary>
        /// Gets or sets file name.
        /// </summary>
        public string FileName { get; set; }

        /// <summary xml:lang="en">
        /// Gets or sets entity's Id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets whether the attachment is embedded in the source e-invoice XML.
        /// </summary>
        public bool? IsEmbedded { get; set; }

        /// <summary>
        /// Gets or sets the external attachment URL. Open this URL instead of downloading the attachment through the API.
        /// </summary>
        public string ExternalUri { get; set; }
    }
}
