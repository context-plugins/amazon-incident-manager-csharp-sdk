<!-- Generated file — do not edit; regenerated with the SDK. -->

# ContactApi — operations

Accessor: `client.ContactApi` · Source: `src/AmazonIncidentManager/Api/ContactApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateContact

- **Auth**: `options.Sigv4`
- **Signature**: `CreateContact(CreateContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateContactOperationRequest` | `src/AmazonIncidentManager/Requests/ContactApi/CreateContactOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonIncidentManager/Models/Enums/XAmzTarget.cs` |
| `CreateContactError` | `src/AmazonIncidentManager/Errors/CreateContactError.cs` |

### DeleteContact

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteContact(DeleteContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteContactOperationRequest` | `src/AmazonIncidentManager/Requests/ContactApi/DeleteContactOperationRequest.cs` |
| `XAmzTargetDeleteContact` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetDeleteContact.cs` |
| `DeleteContactError` | `src/AmazonIncidentManager/Errors/DeleteContactError.cs` |

### GetContact

- **Auth**: `options.Sigv4`
- **Signature**: `GetContact(GetContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactOperationRequest` | `src/AmazonIncidentManager/Requests/ContactApi/GetContactOperationRequest.cs` |
| `XAmzTargetGetContact` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetGetContact.cs` |
| `GetContactError` | `src/AmazonIncidentManager/Errors/GetContactError.cs` |

### ListContacts

- **Auth**: `options.Sigv4`
- **Signature**: `ListContacts(ListContactsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListContactsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContactsOperationRequest` | `src/AmazonIncidentManager/Requests/ContactApi/ListContactsOperationRequest.cs` |
| `XAmzTargetListContacts` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetListContacts.cs` |
| `ListContactsError` | `src/AmazonIncidentManager/Errors/ListContactsError.cs` |

### UpdateContact

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContact(UpdateContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContactOperationRequest` | `src/AmazonIncidentManager/Requests/ContactApi/UpdateContactOperationRequest.cs` |
| `XAmzTargetUpdateContact` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetUpdateContact.cs` |
| `UpdateContactError` | `src/AmazonIncidentManager/Errors/UpdateContactError.cs` |

