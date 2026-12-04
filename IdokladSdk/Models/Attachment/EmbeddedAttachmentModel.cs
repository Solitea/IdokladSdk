namespace IdokladSdk.Models.Attachment
{
    /// <summary>
    /// Metadata of an embedded or external attachment from the source XML.
    /// </summary>
    public class EmbeddedAttachmentModel
    {
        /// <summary>
        /// Gets or sets the document reference identifier from the XML.
        /// </summary>
        public string DocumentReferenceId { get; set; }

        /// <summary>
        /// Gets or sets the occurrence index of the attachment.
        /// </summary>
        public int OccurrenceIndex { get; set; }

        /// <summary>
        /// Gets or sets the file name.
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets the MIME type from the XML.
        /// </summary>
        public string MimeCode { get; set; }

        /// <summary>
        /// Gets or sets the external attachment URL, or null for an embedded attachment.
        /// </summary>
        public string ExternalUri { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the attachment is read-only.
        /// </summary>
        public bool IsReadOnly { get; set; }
    }
}
