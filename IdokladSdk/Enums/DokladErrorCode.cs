namespace IdokladSdk.Enums
{
    /// <summary>
    /// Error codes specific to iDoklad.
    /// </summary>
    public enum DokladErrorCode
    {
        /// <summary>
        /// None
        /// </summary>
        None = 0,

        /// <summary>
        /// System error
        /// </summary>
        System = 500,

        /// <summary>
        /// Bad format error.
        /// </summary>
        BadFormat = 400,

        /// <summary>
        /// The request is too large.
        /// </summary>
        RequestTooLarge = 413,

        /// <summary>
        /// Insufficient rights.
        /// </summary>
        UserRights = 420,

        /// <summary>
        /// Billing error
        /// </summary>
        Billing = 600,

        /// <summary>
        /// Invoice dependency
        /// </summary>
        InvoiceDependency = 101,

        /// <summary>
        /// Cash voucher dependency
        /// </summary>
        CashVoucherDependency = 102,

        /// <summary>
        /// Bank statement item dependency
        /// </summary>
        BankStatementItemDependency = 103,

        /// <summary>
        /// Accounted proforma dependency
        /// </summary>
        AccountedProformaDependency = 104,

        /// <summary>
        /// Credit notes dependency
        /// </summary>
        CreditNotesDependency = 105,

        /// <summary>
        /// Payments dependency
        /// </summary>
        PaymentsDependency = 106,

        /// <summary>
        /// Export error
        /// </summary>
        Export = 107,

        /// <summary>
        /// Imported
        /// </summary>
        Imported = 108,

        /// <summary>
        /// Is registered
        /// </summary>
        IsRegistered = 109,

        /// <summary>
        /// Document has already been paid
        /// </summary>
        AlreadyPaid = 110,

        /// <summary>
        /// Offset conditions not met
        /// </summary>
        OffsetNotPossible = 111,

        /// <summary>
        /// Document has already been accounted
        /// </summary>
        AlreadyAccounted = 112,

        /// <summary>
        /// Document has not been paid
        /// </summary>
        NotPaid = 113,

        /// <summary>
        /// The entity is linked to the recurring invoice.
        /// </summary>
        RecurringInvoicesDependency = 114,

        /// <summary>
        /// The entity is linked to the issued document template.
        /// </summary>
        IssuedDocumentTemplateDependency = 115,

        /// <summary>
        /// Sending of email failed.
        /// </summary>
        SendMailFailed = 116,

        /// <summary>
        /// Cash register deletion failed.
        /// </summary>
        SalesPosEquipmentDependency = 117,

        /// <summary>
        /// Invalid company identification number (IČ/IČO) format.
        /// </summary>
        InvalidIdentificationNumberFormat = 118,

        /// <summary>
        /// Error regarding OSS regime. See exception message for more details.
        /// </summary>
        OssRegime = 119,

        /// <summary>
        /// Attachment maximum count has been exceeded.
        /// </summary>
        MaxAttachmentsCount = 120,

        /// <summary>
        /// Referral invoice cannot be updated.
        /// </summary>
        ReferralInvoice = 121,

        /// <summary>
        /// The daily email send limit has been exceeded.
        /// </summary>
        MailThreshold = 122,

        /// <summary>
        /// Numeric sequence must be unique.
        /// </summary>
        NumericSequenceUniqueness = 123,

        /// <summary>
        /// Exceeded allowed daily registration count.
        /// </summary>
        RegistrationExceeded = 124,

        /// <summary>
        /// Registration email domain in blacklist.
        /// </summary>
        RegistrationForbidden = 125,

        /// <summary>
        /// Using iDoklad API is forbidden.
        /// </summary>
        ApiForbidden = 126,

        /// <summary>
        /// Vat rate type not fond.
        /// </summary>
        VatRateType = 127,

        /// <summary>
        /// Update is not allowed if proforma invoice is already accounted.
        /// </summary>
        UpdateProformaAlreadyAccounted = 128,

        /// <summary>
        /// Update is not allowed for already paid invoices.
        /// </summary>
        UpdateProformaAlreadyPaid = 129,

        /// <summary>
        /// Update is not allowed if payment has a tax document for payment issued for it.
        /// </summary>
        UpdateProformaHasTaxDocuments = 130,

        /// <summary>
        /// Delete is not allowed if proforma invoice is already accounted.
        /// </summary>
        DeleteProformaAlreadyAccounted = 131,

        /// <summary>
        /// Delete id not allowed if payment has a tax document for payment issued for it.
        /// </summary>
        DeleteProformaHasTaxDocuments = 132,

        /// <summary>
        /// Post is not allowed if proforma invoice is already accounted.
        /// </summary>
        PostProformaAlreadyAccounted = 133,

        /// <summary>
        /// Put is not allowed if proforma invoice is already accounted.
        /// </summary>
        PutProformaAlreadyAccounted = 134,

        /// <summary>
        /// Put is not allowed if payment has a tax document for payment issued for it.
        /// </summary>
        PutProformaHasTaxDocuments = 135,

        /// <summary>
        /// Update is not allowed. Cannot be paired with another document.
        /// </summary>
        UpdateCashVoucherFromSalesReceipt = 136,

        /// <summary>
        /// Pairing is not allowed. Proforma Invoice is already accounted.
        /// </summary>
        PairRestricted_ProformaAlreadyAccounted = 137,

        /// <summary>
        /// Pairing is not allowed. Proforma Invoice has Issued Tax Document.
        /// </summary>
        PairRestricted_ProformaHasTaxDocuments = 138,

        /// <summary>
        /// Pairing is not allowed. Document is already paid.
        /// </summary>
        PairRestricted_DocumentIsPaid = 139,

        /// <summary>
        /// Pairing is not allowed. Document is deleted.
        /// </summary>
        PairRestricted_DocumentIsDeleted = 140,

        /// <summary>
        /// Pairing is not allowed. Document has different currency other than cash register or bank account.
        /// </summary>
        PairRestricted_DocumentHasDifferentCurrency = 141,

        /// <summary>
        /// Only certain properties are allowed to be patched for this model.
        /// </summary>
        UpdateRestrictedNotAllowedProperties = 142,

        /// <summary>
        /// No cash register has been found for given currency Id.
        /// </summary>
        NoCashRegisterFoundForCurrency = 143,

        /// <summary>
        /// No bank account has been found for given currency Id.
        /// </summary>
        NoBankAccountFoundForCurrency = 144,

        /// <summary>
        /// Pairing forbidden. Document is already paired.
        /// </summary>
        PairRestrictedDocumentIsPaired = 145,

        /// <summary>
        /// Pairing forbidden. Total price does not match with paired document.
        /// </summary>
        PairRestrictedTotalDoesNotMatch = 146,

        /// <summary>
        /// Pairing forbidden. Document must have one item.
        /// </summary>
        PairRestrictedNotExactlyOneItem = 147,

        /// <summary>
        /// CustomVat is available only for MovementType Issue.
        /// </summary>
        CustomVatRestriction = 148,

        /// <summary>
        /// Reduced items are not allowed to change.
        /// </summary>
        UpdateRestrictedReducedItems = 149,

        /// <summary>
        /// Contains unsupported vat rates with positive total sum.
        /// </summary>
        UnsupportedVatRateWithPositiveSum = 150,

        /// <summary>
        /// Conflict with vat rate and date for vat rate.
        /// </summary>
        ConflictVatRateAndDate = 151,

        /// <summary>
        /// Current subscription is not valid for changing owner.
        /// </summary>
        AgendaChangeOwner_InsufficientSubscription = 152,

        /// <summary>
        /// Target user is not in agenda.
        /// </summary>
        AgendaChangeOwner_UserNotInAgenda = 153,

        /// <summary>
        /// Target user has not verified their email.
        /// </summary>
        AgendaChangeOwner_UserNotVerified = 154,

        /// <summary>
        /// Mail of accountant is not specified in the agenda.
        /// </summary>
        AccountantNotSpecified = 155,

        /// <summary>
        /// Inbox is not registered for current agenda.
        /// </summary>
        Inbox_NotRegistered = 156,

        /// <summary>
        /// Inbox is already enabled.
        /// </summary>
        Inbox_AlreadyEnabled = 157,

        /// <summary>
        /// Inbox is disabled.
        /// </summary>
        Inbox_Disabled = 158,

        /// <summary>
        /// Inbox basic mining has not completed yet.
        /// </summary>
        Inbox_BasicMiningNotCompletedYet = 159,

        /// <summary>
        /// Inbox attachment format is not supported.
        /// </summary>
        Inbox_UnsupportedAttachmentFormat = 160,

        /// <summary>
        /// Inbox attachment is already processed to document.
        /// </summary>
        Inbox_AttachmentAlreadyProcessedToDocument = 161,

        /// <summary>
        /// Inbox attachment is not processed to document.
        /// </summary>
        Inbox_AttachmentNotProcessedToDocument = 162,

        /// <summary>
        /// Inbox attachment has already been processed by AI.
        /// </summary>
        Inbox_AttachmentAiProcessed = 163,

        /// <summary>
        /// Inbox AI review credit is not available.
        /// </summary>
        Inbox_NoCredit = 164,

        /// <summary>
        /// The Expired state cannot be set manually because it is assigned automatically.
        /// </summary>
        SalesOrder_ExpiredStateNotAllowed = 166,

        /// <summary>
        /// Invalid password
        /// </summary>
        Invalid_Password = 169,

        /// <summary>Electronic invoice document was sent to Peppol.</summary>
        EInvoice_DocumentSentToPeppol = 170,

        /// <summary>Electronic invoice is invalid.</summary>
        EInvoice_Invalid = 171,

        /// <summary>Receiving is already configured.</summary>
        EInvoice_ReceivingAlreadyConfigured = 172,

        /// <summary>Sending is already configured.</summary>
        EInvoice_SendingAlreadyConfigured = 173,

        /// <summary>Receiving is configured for another company.</summary>
        EInvoice_ReceivingConfiguredForAnotherCompany = 174,

        /// <summary>Connection to the access point failed.</summary>
        EInvoice_ConnectionFailed = 175,

        /// <summary>Access point authorization failed.</summary>
        EInvoice_Unauthorized = 176,

        /// <summary>Access point scope is invalid.</summary>
        EInvoice_InvalidScope = 177,

        /// <summary>Access point denied the request.</summary>
        EInvoice_Forbidden = 178,

        /// <summary>Access point account is locked.</summary>
        EInvoice_AccountLocked = 179,

        /// <summary>Receiving is configured with the same client ID.</summary>
        EInvoice_ReceivingConfiguredWithSameClientId = 180,

        /// <summary>Changing the Slovak VAT identification number is blocked.</summary>
        EInvoice_VatIdentificationNumberSkChangeBlocked = 181,

        /// <summary>Access point credentials do not match the VAT identification number.</summary>
        EInvoice_CredentialsVatMismatch = 182,

        /// <summary>Document received via Peppol is read only.</summary>
        EInvoice_ReceivedViaPeppolReadOnly = 183,

        /// <summary>The source document is not an electronic invoice.</summary>
        EInvoice_NotEInvoice = 184,

        /// <summary>Electronic invoice sending is not configured.</summary>
        EInvoice_SendingNotConfigured = 185,

        /// <summary>The download of pending documents from the access point could not be checked or started.</summary>
        EInvoice_PendingDocumentsDownloadFailed = 186,

        /// <summary>The tax identification number is missing from the company details.</summary>
        EInvoice_CompanyTaxIdentificationNumberRequired = 187,

        /// <summary>The document has a dependent corrective document.</summary>
        CorrectiveDocumentDependency = 188,

        /// <summary>The electronic document attachment cannot be deleted</summary>
        AttachmentReadOnly = 189,

        /// <summary> The document has unsupported document type </summary>
        UnsupportedDocumentType = 190,
    }
}
