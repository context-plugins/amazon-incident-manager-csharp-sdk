<!-- Generated file — do not edit; regenerated with the SDK. -->

# ListResponsePlans — operations

Accessor: `client.ListResponsePlans` · Source: `src/AmazonIncidentManager/Api/ListResponsePlans.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListResponsePlansInvoke

- **Server group**: `DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListResponsePlansInvoke(ListResponsePlansOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListResponsePlansOutput`
- **Error**: `ApiException<ListResponsePlansError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListResponsePlansOperationRequest` | `src/AmazonIncidentManager/Requests/ListResponsePlans/ListResponsePlansOperationRequest.cs` |
| `ListResponsePlansRequest` | `src/AmazonIncidentManager/Models/ListResponsePlansRequest.cs` |
| `ListResponsePlansOutput` | `src/AmazonIncidentManager/Models/ListResponsePlansOutput.cs` |
| `ListResponsePlansError` | `src/AmazonIncidentManager/Errors/ListResponsePlansError.cs` |
| `ValidationExceptionModel` | `src/AmazonIncidentManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIncidentManager/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonIncidentManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIncidentManager/Models/InternalServerException.cs` |

