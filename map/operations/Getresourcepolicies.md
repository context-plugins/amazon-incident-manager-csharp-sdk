<!-- Generated file — do not edit; regenerated with the SDK. -->

# Getresourcepolicies — operations

Accessor: `client.Getresourcepolicies` · Source: `src/AmazonIncidentManager/Api/Getresourcepolicies.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetResourcePolicies

- **Server group**: `DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetResourcePolicies(GetResourcePoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Query params (wire ← C#)**: `resourceArn` ← `ResourceArn`
- **Returns**: `GetResourcePoliciesOutput`
- **Error**: `ApiException<GetResourcePoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourcePoliciesOperationRequest` | `src/AmazonIncidentManager/Requests/Getresourcepolicies/GetResourcePoliciesOperationRequest.cs` |
| `GetResourcePoliciesRequest` | `src/AmazonIncidentManager/Models/GetResourcePoliciesRequest.cs` |
| `GetResourcePoliciesOutput` | `src/AmazonIncidentManager/Models/GetResourcePoliciesOutput.cs` |
| `GetResourcePoliciesError` | `src/AmazonIncidentManager/Errors/GetResourcePoliciesError.cs` |
| `ValidationExceptionModel` | `src/AmazonIncidentManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIncidentManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIncidentManager/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIncidentManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIncidentManager/Models/InternalServerException.cs` |

