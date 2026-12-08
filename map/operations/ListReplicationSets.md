<!-- Generated file — do not edit; regenerated with the SDK. -->

# ListReplicationSets — operations

Accessor: `client.ListReplicationSets` · Source: `src/AmazonIncidentManager/Api/ListReplicationSets.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListReplicationSetsInvoke

- **Server group**: `DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListReplicationSetsInvoke(ListReplicationSetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListReplicationSetsOutput`
- **Error**: `ApiException<ListReplicationSetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListReplicationSetsOperationRequest` | `src/AmazonIncidentManager/Requests/ListReplicationSets/ListReplicationSetsOperationRequest.cs` |
| `ListReplicationSetsRequest` | `src/AmazonIncidentManager/Models/ListReplicationSetsRequest.cs` |
| `ListReplicationSetsOutput` | `src/AmazonIncidentManager/Models/ListReplicationSetsOutput.cs` |
| `ListReplicationSetsError` | `src/AmazonIncidentManager/Errors/ListReplicationSetsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIncidentManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIncidentManager/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonIncidentManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIncidentManager/Models/InternalServerException.cs` |

