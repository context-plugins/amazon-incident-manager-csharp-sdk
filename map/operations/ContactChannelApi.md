<!-- Generated file — do not edit; regenerated with the SDK. -->

# ContactChannelApi — operations

Accessor: `client.ContactChannelApi` · Source: `src/AmazonIncidentManager/Api/ContactChannelApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateContactChannel

- **Auth**: `options.Sigv4`
- **Signature**: `CreateContactChannel(CreateContactChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateContactChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateContactChannelOperationRequest` | `src/AmazonIncidentManager/Requests/ContactChannelApi/CreateContactChannelOperationRequest.cs` |
| `XAmzTargetAwsSystemsManagerIncidentManagerContactChannelApi` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetAwsSystemsManagerIncidentManagerContactChannelApi.cs` |
| `CreateContactChannelError` | `src/AmazonIncidentManager/Errors/CreateContactChannelError.cs` |

### DeleteContactChannel

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteContactChannel(DeleteContactChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteContactChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteContactChannelOperationRequest` | `src/AmazonIncidentManager/Requests/ContactChannelApi/DeleteContactChannelOperationRequest.cs` |
| `XAmzTargetDeleteContactChannel` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetDeleteContactChannel.cs` |
| `DeleteContactChannelError` | `src/AmazonIncidentManager/Errors/DeleteContactChannelError.cs` |

### GetContactChannel

- **Auth**: `options.Sigv4`
- **Signature**: `GetContactChannel(GetContactChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetContactChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactChannelOperationRequest` | `src/AmazonIncidentManager/Requests/ContactChannelApi/GetContactChannelOperationRequest.cs` |
| `XAmzTargetGetContactChannel` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetGetContactChannel.cs` |
| `GetContactChannelError` | `src/AmazonIncidentManager/Errors/GetContactChannelError.cs` |

### ListContactChannels

- **Auth**: `options.Sigv4`
- **Signature**: `ListContactChannels(ListContactChannelsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListContactChannelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContactChannelsOperationRequest` | `src/AmazonIncidentManager/Requests/ContactChannelApi/ListContactChannelsOperationRequest.cs` |
| `XAmzTargetListContactChannels` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetListContactChannels.cs` |
| `ListContactChannelsError` | `src/AmazonIncidentManager/Errors/ListContactChannelsError.cs` |

### UpdateContactChannel

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContactChannel(UpdateContactChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateContactChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContactChannelOperationRequest` | `src/AmazonIncidentManager/Requests/ContactChannelApi/UpdateContactChannelOperationRequest.cs` |
| `XAmzTargetUpdateContactChannel` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetUpdateContactChannel.cs` |
| `UpdateContactChannelError` | `src/AmazonIncidentManager/Errors/UpdateContactChannelError.cs` |

