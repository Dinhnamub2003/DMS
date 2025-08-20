# Project.Data - Class Specifications

## Table of Contents
1. [Document Management Entities](#document-management-entities)
2. [User Management Entities](#user-management-entities)
3. [Organization Management Entities](#organization-management-entities)
4. [File Management Entities](#file-management-entities)
5. [Communication Entities](#communication-entities)
6. [Audit & Tracking Entities](#audit--tracking-entities)

---

## Document Management Entities

### 1. Document
**Purpose**: Core document entity representing all types of documents in the system

**Attributes**:
- `Summary` (string): Document summary or title
- `Urgency` (UrgencyLevel): Document urgency level
- `Security` (SecurityLevel): Document security classification
- `Type` (DocumentType): Document type classification
- `ProcessingEndDate` (DateTime?): Deadline for document processing
- `ProcessingContent` (string): Content description for processing
- `WorkflowId` (int): Reference to workflow process
- `Status` (DocumentStatus): Current document status
- `Location` (LocationType): Document physical location
- `SymbolNumber` (string): Official document symbol number
- `CategoryId` (int): Foreign key to document category
- `DeptId` (int): Foreign key to responsible department
- `OrganizationId` (int): Foreign key to organization
- `TrackingBookId` (int?): Optional reference to tracking book

**Methods**:
- `GetDocumentStatus()`: Retrieve current document status
- `UpdateStatus(newStatus)`: Update document status
- `IsOverdue()`: Check if document processing is past deadline
- `GetUrgencyLevel()`: Get current urgency level

### 2. DocumentFeedback
**Purpose**: Entity for storing user feedback and comments on documents

**Attributes**:
- `DocumentId` (int): Foreign key to the document
- `UserId` (int): Foreign key to user providing feedback
- `FeedbackContent` (string): Content of the feedback
- `FeedbackType` (FeedbackType): Type of feedback
- `IsResolved` (bool): Flag indicating if feedback addressed
- `ResolvedBy` (int?): User who resolved feedback
- `ResolvedDate` (DateTimeOffset?): Date when feedback resolved

**Methods**:
- `MarkAsResolved(resolvedBy)`: Mark feedback as resolved
- `IsFeedbackValid()`: Validate feedback content
- `GetFeedbackAge()`: Calculate how long feedback open

### 3. DocumentHistory
**Purpose**: Audit trail entity for tracking all changes on documents

**Attributes**:
- `DocumentId` (int): Foreign key to the document
- `UserId` (int): User who performed the action
- `Action` (DocumentAction): Type of action performed
- `ActionDetails` (string): Detailed description of action
- `PreviousValue` (string): Previous value before change
- `NewValue` (string): New value after change
- `Timestamp` (DateTimeOffset): Exact time of action

**Methods**:
- `CreateHistoryEntry(action, details)`: Create new history entry
- `GetDocumentTimeline()`: Get chronological timeline
- `GetLastAction()`: Get most recent action

### 4. DocumentProcess
**Purpose**: Entity for managing document workflow processes

**Attributes**:
- `DocumentId` (int): Foreign key to the document
- `UserId` (int): User responsible for processing
- `ProcessType` (ProcessType): Type of process
- `Status` (ProcessStatus): Current status of process step
- `Comments` (string): Comments from processor
- `ProcessDate` (DateTimeOffset): Date when step completed
- `DueDate` (DateTimeOffset?): Deadline for step
- `Priority` (ProcessPriority): Priority level for step

**Methods**:
- `CompleteProcess(comments)`: Mark process step completed
- `IsOverdue()`: Check if process step past due
- `GetProcessDuration()`: Calculate time taken
- `AssignToUser(newUserId)`: Reassign to different user

### 5. DocumentShared
**Purpose**: Entity for managing document sharing permissions

**Attributes**:
- `DocumentId` (int): Foreign key to shared document
- `UserId` (int): User with whom document shared
- `Status` (DocumentShareStatus): Current sharing status
- `Purpose` (SharePurpose): Reason for sharing
- `IsViewable` (bool): Whether user can view
- `IsEditable` (bool): Whether user can edit
- `IsDeletable` (bool): Whether user can delete
- `ExpiryDate` (DateTimeOffset?): When sharing expires
- `AccessToken` (string): Secure token for access

**Methods**:
- `GrantAccess(permissions)`: Grant document access
- `RevokeAccess()`: Revoke document access
- `IsAccessExpired()`: Check if access expired
- `UpdatePermissions(newPermissions)`: Update permissions

### 6. DocumentTrackingBook
**Purpose**: Entity linking documents to tracking books

**Attributes**:
- `DocumentId` (int): Foreign key to document
- `TrackingBookId` (int): Foreign key to tracking book
- `RegistrationNumber` (string): Sequential registration number
- `RegistrationDate` (DateTimeOffset): Date when registered
- `PageNumber` (int): Page number in tracking book
- `Notes` (string): Additional tracking notes
- `IsActive` (bool): Whether tracking entry active

**Methods**:
- `RegisterDocument(registrationNumber)`: Register document
- `DeactivateTracking()`: Deactivate tracking entry
- `GetTrackingInfo()`: Get formatted tracking info
- `UpdateNotes(newNotes)`: Update tracking notes

### 7. DocumentTransfer
**Purpose**: Entity for managing document transfers

**Attributes**:
- `DocumentId` (int): Foreign key to document
- `FromDeptId` (int): Source department
- `ToDeptId` (int): Destination department
- `TransferReason` (string): Reason for transfer
- `TransferDate` (DateTimeOffset): Transfer initiation date
- `Status` (TransferStatus): Current transfer status
- `TransferredBy` (int): User who initiated transfer
- `ReceivedBy` (int?): User who received transfer

**Methods**:
- `InitiateTransfer(reason)`: Start transfer process
- `CompleteTransfer(receivedBy)`: Mark transfer completed
- `RejectTransfer(rejectionReason)`: Reject transfer
- `GetTransferDuration()`: Calculate transfer time

---

## User Management Entities

### 8. AppUser
**Purpose**: User entity extending IdentityUser with custom properties

**Attributes**:
- `FirstName` (string): User's first name
- `LastName` (string): User's last name
- `Avatar` (string): URL to profile picture
- `Dob` (DateTime?): Date of birth
- `Gender` (bool): Gender (true=male, false=female)
- `Status` (int): User account status
- `OrganizationId` (int?): Foreign key to organization
- `DeptId` (int?): Foreign key to department
- `RoleId` (int?): Foreign key to role

**Methods**:
- `Undo()`: Restore soft-deleted account
- `FullName`: Get user's full name
- `DisplayName`: Get user's display name
- `HasPassword`: Check if password set
- `RoleName`: Get user's role name

### 9. AppRole
**Purpose**: Role entity extending IdentityRole with custom properties

**Attributes**:
- `DisplayName` (string): Human-readable role name
- `Description` (string): Detailed role description
- `OrganizationId` (int?): Foreign key to organization
- `IsCustom` (bool): Whether role is custom
- `Status` (int): Role status

**Methods**:
- `IsSystemRole()`: Check if system-defined
- `IsCustomRole()`: Check if custom-defined
- `GetRoleInfo()`: Get formatted role info
- `UpdateStatus(newStatus)`: Update role status

### 10. Permission
**Purpose**: Entity defining system permissions for access control

**Attributes**:
- `Code` (string): Unique permission code
- `DisplayName` (string): Human-readable permission name
- `Description` (string): Detailed permission description
- `Category` (string): Permission category grouping
- `IsActive` (bool): Whether permission active

**Methods**:
- `IsActive()`: Check if permission active
- `GetPermissionInfo()`: Get formatted permission info
- `UpdateStatus(isActive)`: Update permission status

### 11. RolePermission
**Purpose**: Entity linking roles to permissions

**Attributes**:
- `RoleId` (int): Foreign key to role
- `RoleName` (string): Name of the role
- `PermissionId` (int): Foreign key to permission
- `PermissionName` (string): Name of the permission
- `IsActive` (bool): Whether link active

**Methods**:
- `IsActive()`: Check if link active
- `GetLinkInfo()`: Get formatted link info
- `UpdateStatus(isActive)`: Update link status

### 12. UserPermission
**Purpose**: Entity for granting specific permissions to users

**Attributes**:
- `UserId` (int): Foreign key to user
- `PermissionId` (int): Foreign key to permission
- `GrantedBy` (int): User who granted permission
- `GrantedDate` (DateTimeOffset): Date when granted
- `ExpiryDate` (DateTimeOffset?): When permission expires
- `IsActive` (bool): Whether permission active
- `Reason` (string): Reason for granting

**Methods**:
- `IsActive()`: Check if permission active
- `IsExpired()`: Check if permission expired
- `RevokePermission()`: Revoke user permission
- `ExtendPermission(newExpiryDate)`: Extend expiry date
- `GetPermissionInfo()`: Get formatted permission info

---

## Organization Management Entities

### 13. Organization
**Purpose**: Entity representing organizations in the system

**Attributes**:
- `Name` (string): Organization name
- `Description` (string): Detailed description
- `Status` (int): Organization status

**Methods**:
- `IsActive()`: Check if organization active
- `GetOrganizationInfo()`: Get formatted info
- `UpdateStatus(newStatus)`: Update status

### 14. Department
**Purpose**: Entity representing departments within organizations

**Attributes**:
- `Name` (string): Department name
- `Description` (string): Detailed description
- `Status` (int): Department status
- `OrganizationId` (int): Foreign key to organization

**Methods**:
- `IsActive()`: Check if department active
- `GetDepartmentInfo()`: Get formatted info
- `UpdateStatus(newStatus)`: Update status

### 15. Category
**Purpose**: Entity for categorizing documents and tracking books

**Attributes**:
- `Name` (string): Category name
- `Description` (string): Detailed description
- `Acronym` (string): Short abbreviation
- `Status` (int): Category status
- `DeptId` (int): Foreign key to department

**Methods**:
- `IsActive()`: Check if category active
- `GetCategoryInfo()`: Get formatted info
- `UpdateStatus(newStatus)`: Update status

---

## File Management Entities

### 16. FileUpload
**Purpose**: Entity for managing file attachments with encryption

**Attributes**:
- `DocumentId` (int): Foreign key to document
- `Version` (string): File version number
- `Path` (string): File storage path
- `EncryptedFileName` (string): Encrypted filename
- `FileSize` (long): File size in bytes
- `IsRelatedDoc` (bool): Whether related document
- `IsEncryptedFile` (bool): Whether content encrypted
- `EncryptedKey` (string): Encryption key

**Methods**:
- `GetFileSizeMB()`: Get size in megabytes
- `IsEncrypted()`: Check if file encrypted
- `GetFileExtension()`: Get file extension
- `UpdateVersion(newVersion)`: Update version

---

## Communication Entities

### 17. Notification
**Purpose**: Entity for managing user notifications

**Attributes**:
- `UserId` (int): Notification recipient
- `Type` (string): Notification type
- `Message` (string): Notification content
- `IsRead` (bool): Whether read
- `RelatedEntityId` (int?): Related entity ID
- `RelatedEntityType` (string): Related entity type
- `Link` (string): Navigation link

**Methods**:
- `MarkAsRead()`: Mark as read
- `MarkAsUnread()`: Mark as unread
- `IsRead()`: Check if read
- `GetNotificationAge()`: Calculate age
- `Undo()`: Restore soft-deleted

### 18. EmailRequestQueue
**Purpose**: Entity for managing email requests in queue

**Attributes**:
- `Subject` (string): Email subject
- `MsgBody` (string): Message body
- `ToList` (string): Recipient addresses
- `CcList` (string): CC addresses
- `BccList` (string): BCC addresses
- `RequestTime` (DateTime): Queue time
- `SentTime` (DateTime?): Send time
- `IsHtml` (bool): HTML format flag
- `Retry` (bool): Retry flag
- `NumberOfTimeRetried` (int): Retry count
- `Status` (EmailRequestStatus): Current status
- `ExpectedSendTime` (DateTime?): Scheduled time
- `AttachmentsJson` (string): Attachment info

**Methods**:
- `MarkAsSent()`: Mark as sent
- `IncrementRetryCount()`: Increment retry counter
- `IsOverdue()`: Check if overdue
- `GetQueueDuration()`: Calculate queue time

### 19. EmailTemplate
**Purpose**: Entity for managing reusable email templates

**Attributes**:
- `Keyword` (string): Unique identifier
- `Name` (string): Template name
- `Description` (string): Detailed description
- `Subject` (string): Subject template
- `ToList` (string): Default recipient list
- `CcList` (string): Default CC list
- `BccList` (string): Default BCC list
- `MsgBody` (string): Body template
- `IsHtml` (bool): HTML format flag
- `Retry` (bool): Retry flag
- `IsActive` (bool): Active status
- `AvailablePlaceholders` (string): Available placeholders
- `CreatedDate` (DateTime): Creation date
- `ModifiedDate` (DateTime?): Modification date
- `CreatedBy` (string): Creator
- `ModifiedBy` (string): Modifier

**Methods**:
- `IsActive()`: Check if active
- `GetTemplateInfo()`: Get formatted info
- `UpdateStatus(isActive)`: Update status
- `GetPlaceholders()`: Parse placeholders
- `ValidateTemplate()`: Validate format

---

## Audit & Tracking Entities

### 20. TrackingBook
**Purpose**: Entity for managing document tracking books

**Attributes**:
- `Name` (string): Tracking book name
- `Status` (TrackingBookStatus): Current status
- `Type` (TrackingBookType): Book type
- `StartNumber` (int): Starting number
- `DisplayOrderNumber` (int): Display order
- `ResetBook` (bool): Reset numbering annually
- `StartDate` (DateTime): Start date
- `EndDate` (DateTime): End date
- `OrganizationId` (int): Foreign key to organization

**Methods**:
- `GetNextNumber()`: Get next available number
- `IsActive()`: Check if active
- `ResetNumbering()`: Reset numbering
- `GetBookInfo()`: Get formatted info

### 21. TrackingBookCategory
**Purpose**: Entity for categorizing tracking books

**Attributes**:
- `Name` (string): Category name
- `Description` (string): Detailed description
- `Acronym` (string): Short abbreviation
- `Status` (int): Category status
- `DisplayOrder` (int): Display order

**Methods**:
- `IsActive()`: Check if active
- `GetCategoryInfo()`: Get formatted info
- `UpdateStatus(newStatus)`: Update status

### 22. Administrator
**Purpose**: Entity for tracking book administrators

**Attributes**:
- `UserId` (int): Foreign key to user
- `TrackingBookId` (int): Foreign key to tracking book

**Methods**:
- `IsAdministrator()`: Check if administrator
- `GetAdminInfo()`: Get formatted info
- `UpdateTrackingBook(newId)`: Update tracking book

### 23. Follower
**Purpose**: Entity for users following tracking books

**Attributes**:
- `UserId` (int): Foreign key to user
- `TrackingBookId` (int): Foreign key to tracking book

**Methods**:
- `IsFollower()`: Check if follower
- `GetFollowerInfo()`: Get formatted info
- `UpdateTrackingBook(newId)`: Update tracking book

### 24. ReferenceTemplate
**Purpose**: Entity for reference number templates

**Attributes**:
- `TemplateReferenceNumber` (string): Template format
- `NumberingType` (NumberingType): Numbering system type
- `ValueReferenceNumber` (string): Actual reference number
- `TrackingBookId` (int): Foreign key to tracking book

**Methods**:
- `GetTemplateInfo()`: Get formatted info
- `UpdateReferenceNumber(newNumber)`: Update number
- `IsValidTemplate()`: Validate format

### 25. ComponentReferenceTemplate
**Purpose**: Entity for template components

**Attributes**:
- `Element` (string): Template element description
- `Acronym` (string): Short abbreviation

**Methods**:
- `GetElementInfo()`: Get formatted info
- `UpdateAcronym(newAcronym)`: Update acronym
- `IsValidElement()`: Validate format

---

## Authentication & Security Entities

### 26. AppRefreshToken
**Purpose**: Entity for JWT refresh tokens

**Attributes**:
- `UserId` (int): Foreign key to user
- `Token` (string): Refresh token value
- `JwtId` (string): JWT ID for revocation
- `Expires` (DateTimeOffset): Expiration timestamp
- `Created` (DateTimeOffset): Creation timestamp
- `Revoked` (DateTimeOffset?): Revocation timestamp
- `ReplacedByToken` (string): New token reference
- `ReasonRevoked` (string): Revocation reason

**Methods**:
- `IsExpired()`: Check if expired
- `IsRevoked()`: Check if revoked
- `IsActive()`: Check if active
- `RevokeToken(reason)`: Revoke token
- `ReplaceToken(newToken)`: Replace with new
- `GetTokenAge()`: Calculate age
- `GetRemainingTime()`: Calculate remaining time
- `Undo()`: Restore soft-deleted

---

## Organization Linking Entities

### 27. OrganizationInvitation
**Purpose**: Entity for organization linking invitations

**Attributes**:
- `SenderOrganizationId` (int): Inviting organization
- `ReceiverOrganizationId` (int): Invited organization
- `SenderUserId` (int): User sending invitation
- `ReceiverUserId` (int?): User handling invitation
- `InvitationDate` (DateTimeOffset): Send date
- `ExpiryDate` (DateTimeOffset): Expiration date
- `Status` (InvitationStatus): Current status
- `AcceptanceDate` (DateTimeOffset?): Acceptance date
- `Message` (string): Optional message
- `IsCheck` (bool): Viewed/processed flag

**Methods**:
- `IsExpired()`: Check if expired
- `AcceptInvitation(receiverUserId)`: Accept invitation
- `RejectInvitation()`: Reject invitation
- `MarkAsViewed()`: Mark as viewed
- `GetInvitationAge()`: Calculate age
- `IsPending()`: Check if pending

### 28. OrganizationLink
**Purpose**: Entity for active organization links

**Attributes**:
- `Organization1Id` (int): First organization
- `Organization2Id` (int): Second organization
- `LinkDate` (DateTimeOffset): Establishment date
- `Status` (LinkStatus): Current status
- `TerminatedDate` (DateTimeOffset?): Termination date

**Methods**:
- `IsActive()`: Check if active
- `TerminateLink()`: Terminate link
- `GetLinkDuration()`: Calculate duration
- `GetLinkInfo()`: Get formatted info
- `ReactivateLink()`: Reactivate link

### 29. InvitationToken
**Purpose**: Entity for secure invitation tokens

**Attributes**:
- `Token` (string): Secure token string
- `InvitationId` (int): Foreign key to invitation
- `SenderUserId` (int): User who sent invitation
- `CreatedAt` (DateTime): Creation timestamp
- `ExpiresAt` (DateTime): Expiration timestamp
- `IsUsed` (bool): Usage flag
- `UsedAt` (DateTime?): Usage timestamp
- `UsedBy` (int?): User who used token
- `InvitationType` (string): Invitation type

**Methods**:
- `IsExpired()`: Check if expired
- `IsUsed()`: Check if used
- `UseToken(usedBy)`: Mark as used
- `IsValid()`: Check if valid
- `GetTokenAge()`: Calculate age
- `GetRemainingTime()`: Calculate remaining time

---

## Summary

This documentation covers all 31 entities in the Project.Data package, providing a comprehensive overview of the Document Management System (DMS) architecture. The system is designed with:

- **Clear separation of concerns** between different entity types
- **Comprehensive audit trail** for all document operations
- **Flexible permission system** for access control
- **Multi-tenant support** through organization hierarchy
- **Real-time communication** capabilities
- **Secure file management** with encryption support

Each entity follows consistent patterns with proper foreign key relationships, audit fields, and soft delete capabilities where appropriate.

