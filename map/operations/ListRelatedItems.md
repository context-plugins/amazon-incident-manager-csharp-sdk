<!-- Generated file — do not edit; regenerated with the SDK. -->

# ListRelatedItems — operations

Accessor: `client.ListRelatedItems` · Source: `src/AmazonIncidentManager/Api/ListRelatedItems.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListRelatedItemsInvoke

- **Server group**: `DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListRelatedItemsInvoke(ListRelatedItemsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListRelatedItemsOutput`
- **Error**: `ApiException<ListRelatedItemsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRelatedItemsOperationRequest` | `src/AmazonIncidentManager/Requests/ListRelatedItems/ListRelatedItemsOperationRequest.cs` |
| `ListRelatedItemsRequest` | `src/AmazonIncidentManager/Models/ListRelatedItemsRequest.cs` |
| `ListRelatedItemsOutput` | `src/AmazonIncidentManager/Models/ListRelatedItemsOutput.cs` |
| `ListRelatedItemsError` | `src/AmazonIncidentManager/Errors/ListRelatedItemsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIncidentManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIncidentManager/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonIncidentManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIncidentManager/Models/InternalServerException.cs` |

