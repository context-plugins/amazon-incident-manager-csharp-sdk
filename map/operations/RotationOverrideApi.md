<!-- Generated file — do not edit; regenerated with the SDK. -->

# RotationOverrideApi — operations

Accessor: `client.RotationOverrideApi` · Source: `src/AmazonIncidentManager/Api/RotationOverrideApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRotationOverride

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRotationOverride(CreateRotationOverrideOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateRotationOverrideError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRotationOverrideOperationRequest` | `src/AmazonIncidentManager/Requests/RotationOverrideApi/CreateRotationOverrideOperationRequest.cs` |
| `XAmzTargetAwsSystemsManagerIncidentManagerRotationOverrideApi` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetAwsSystemsManagerIncidentManagerRotationOverrideApi.cs` |
| `CreateRotationOverrideError` | `src/AmazonIncidentManager/Errors/CreateRotationOverrideError.cs` |

### DeleteRotationOverride

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRotationOverride(DeleteRotationOverrideOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteRotationOverrideError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRotationOverrideOperationRequest` | `src/AmazonIncidentManager/Requests/RotationOverrideApi/DeleteRotationOverrideOperationRequest.cs` |
| `XAmzTargetDeleteRotationOverride` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetDeleteRotationOverride.cs` |
| `DeleteRotationOverrideError` | `src/AmazonIncidentManager/Errors/DeleteRotationOverrideError.cs` |

### GetRotationOverride

- **Auth**: `options.Sigv4`
- **Signature**: `GetRotationOverride(GetRotationOverrideOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetRotationOverrideError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRotationOverrideOperationRequest` | `src/AmazonIncidentManager/Requests/RotationOverrideApi/GetRotationOverrideOperationRequest.cs` |
| `XAmzTargetGetRotationOverride` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetGetRotationOverride.cs` |
| `GetRotationOverrideError` | `src/AmazonIncidentManager/Errors/GetRotationOverrideError.cs` |

### ListRotationOverrides

- **Auth**: `options.Sigv4`
- **Signature**: `ListRotationOverrides(ListRotationOverridesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListRotationOverridesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRotationOverridesOperationRequest` | `src/AmazonIncidentManager/Requests/RotationOverrideApi/ListRotationOverridesOperationRequest.cs` |
| `XAmzTargetListRotationOverrides` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetListRotationOverrides.cs` |
| `ListRotationOverridesError` | `src/AmazonIncidentManager/Errors/ListRotationOverridesError.cs` |

