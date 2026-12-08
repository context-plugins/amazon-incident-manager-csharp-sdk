<!-- Generated file — do not edit; regenerated with the SDK. -->

# StartIncident — operations

Accessor: `client.StartIncident` · Source: `src/AmazonIncidentManager/Api/StartIncident.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### StartIncidentInvoke

- **Server group**: `DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartIncidentInvoke(StartIncidentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartIncidentOutput`
- **Error**: `ApiException<StartIncidentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartIncidentOperationRequest` | `src/AmazonIncidentManager/Requests/StartIncident/StartIncidentOperationRequest.cs` |
| `StartIncidentRequest` | `src/AmazonIncidentManager/Models/StartIncidentRequest.cs` |
| `StartIncidentOutput` | `src/AmazonIncidentManager/Models/StartIncidentOutput.cs` |
| `StartIncidentError` | `src/AmazonIncidentManager/Errors/StartIncidentError.cs` |
| `ValidationExceptionModel` | `src/AmazonIncidentManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIncidentManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIncidentManager/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonIncidentManager/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonIncidentManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIncidentManager/Models/InternalServerException.cs` |

