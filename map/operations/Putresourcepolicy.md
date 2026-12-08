<!-- Generated file — do not edit; regenerated with the SDK. -->

# Putresourcepolicy — operations

Accessor: `client.Putresourcepolicy` · Source: `src/AmazonIncidentManager/Api/Putresourcepolicy.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### PutResourcePolicy

- **Server group**: `DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutResourcePolicy(PutResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PutResourcePolicyOutput`
- **Error**: `ApiException<PutResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutResourcePolicyOperationRequest` | `src/AmazonIncidentManager/Requests/Putresourcepolicy/PutResourcePolicyOperationRequest.cs` |
| `PutResourcePolicyRequest` | `src/AmazonIncidentManager/Models/PutResourcePolicyRequest.cs` |
| `PutResourcePolicyOutput` | `src/AmazonIncidentManager/Models/PutResourcePolicyOutput.cs` |
| `PutResourcePolicyError` | `src/AmazonIncidentManager/Errors/PutResourcePolicyError.cs` |
| `ValidationExceptionModel` | `src/AmazonIncidentManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIncidentManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIncidentManager/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIncidentManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIncidentManager/Models/InternalServerException.cs` |

