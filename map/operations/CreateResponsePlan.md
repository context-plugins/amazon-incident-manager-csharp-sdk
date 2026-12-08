<!-- Generated file — do not edit; regenerated with the SDK. -->

# CreateResponsePlan — operations

Accessor: `client.CreateResponsePlan` · Source: `src/AmazonIncidentManager/Api/CreateResponsePlan.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateResponsePlanInvoke

- **Server group**: `DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateResponsePlanInvoke(CreateResponsePlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateResponsePlanOutput`
- **Error**: `ApiException<CreateResponsePlanError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateResponsePlanOperationRequest` | `src/AmazonIncidentManager/Requests/CreateResponsePlan/CreateResponsePlanOperationRequest.cs` |
| `CreateResponsePlanRequest` | `src/AmazonIncidentManager/Models/CreateResponsePlanRequest.cs` |
| `CreateResponsePlanOutput` | `src/AmazonIncidentManager/Models/CreateResponsePlanOutput.cs` |
| `CreateResponsePlanError` | `src/AmazonIncidentManager/Errors/CreateResponsePlanError.cs` |
| `ValidationExceptionModel` | `src/AmazonIncidentManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIncidentManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIncidentManager/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonIncidentManager/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonIncidentManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIncidentManager/Models/InternalServerException.cs` |

