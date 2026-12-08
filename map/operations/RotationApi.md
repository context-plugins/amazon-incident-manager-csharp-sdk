<!-- Generated file — do not edit; regenerated with the SDK. -->

# RotationApi — operations

Accessor: `client.RotationApi` · Source: `src/AmazonIncidentManager/Api/RotationApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRotation

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRotation(CreateRotationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateRotationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRotationOperationRequest` | `src/AmazonIncidentManager/Requests/RotationApi/CreateRotationOperationRequest.cs` |
| `XAmzTargetAwsSystemsManagerIncidentManagerRotationApi` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetAwsSystemsManagerIncidentManagerRotationApi.cs` |
| `CreateRotationError` | `src/AmazonIncidentManager/Errors/CreateRotationError.cs` |

### DeleteRotation

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRotation(DeleteRotationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteRotationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRotationOperationRequest` | `src/AmazonIncidentManager/Requests/RotationApi/DeleteRotationOperationRequest.cs` |
| `XAmzTargetDeleteRotation` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetDeleteRotation.cs` |
| `DeleteRotationError` | `src/AmazonIncidentManager/Errors/DeleteRotationError.cs` |

### GetRotation

- **Auth**: `options.Sigv4`
- **Signature**: `GetRotation(GetRotationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetRotationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRotationOperationRequest` | `src/AmazonIncidentManager/Requests/RotationApi/GetRotationOperationRequest.cs` |
| `XAmzTargetGetRotation` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetGetRotation.cs` |
| `GetRotationError` | `src/AmazonIncidentManager/Errors/GetRotationError.cs` |

### ListRotations

- **Auth**: `options.Sigv4`
- **Signature**: `ListRotations(ListRotationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListRotationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRotationsOperationRequest` | `src/AmazonIncidentManager/Requests/RotationApi/ListRotationsOperationRequest.cs` |
| `XAmzTargetListRotations` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetListRotations.cs` |
| `ListRotationsError` | `src/AmazonIncidentManager/Errors/ListRotationsError.cs` |

### UpdateRotation

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRotation(UpdateRotationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateRotationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRotationOperationRequest` | `src/AmazonIncidentManager/Requests/RotationApi/UpdateRotationOperationRequest.cs` |
| `XAmzTargetUpdateRotation` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetUpdateRotation.cs` |
| `UpdateRotationError` | `src/AmazonIncidentManager/Errors/UpdateRotationError.cs` |

