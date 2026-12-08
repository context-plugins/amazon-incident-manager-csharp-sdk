<!-- Generated file — do not edit; regenerated with the SDK. -->

# DeleteResponsePlan — operations

Accessor: `client.DeleteResponsePlan` · Source: `src/AmazonIncidentManager/Api/DeleteResponsePlan.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteResponsePlanInvoke

- **Server group**: `DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteResponsePlanInvoke(DeleteResponsePlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteResponsePlanError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteResponsePlanOperationRequest` | `src/AmazonIncidentManager/Requests/DeleteResponsePlan/DeleteResponsePlanOperationRequest.cs` |
| `DeleteResponsePlanRequest` | `src/AmazonIncidentManager/Models/DeleteResponsePlanRequest.cs` |
| `DeleteResponsePlanError` | `src/AmazonIncidentManager/Errors/DeleteResponsePlanError.cs` |
| `ValidationExceptionModel` | `src/AmazonIncidentManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIncidentManager/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonIncidentManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIncidentManager/Models/InternalServerException.cs` |

