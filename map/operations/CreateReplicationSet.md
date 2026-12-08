<!-- Generated file — do not edit; regenerated with the SDK. -->

# CreateReplicationSet — operations

Accessor: `client.CreateReplicationSet` · Source: `src/AmazonIncidentManager/Api/CreateReplicationSet.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateReplicationSetInvoke

- **Server group**: `DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateReplicationSetInvoke(CreateReplicationSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateReplicationSetOutput`
- **Error**: `ApiException<CreateReplicationSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReplicationSetOperationRequest` | `src/AmazonIncidentManager/Requests/CreateReplicationSet/CreateReplicationSetOperationRequest.cs` |
| `CreateReplicationSetRequest` | `src/AmazonIncidentManager/Models/CreateReplicationSetRequest.cs` |
| `CreateReplicationSetOutput` | `src/AmazonIncidentManager/Models/CreateReplicationSetOutput.cs` |
| `CreateReplicationSetError` | `src/AmazonIncidentManager/Errors/CreateReplicationSetError.cs` |
| `ValidationExceptionModel` | `src/AmazonIncidentManager/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonIncidentManager/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonIncidentManager/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonIncidentManager/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonIncidentManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIncidentManager/Models/InternalServerException.cs` |

