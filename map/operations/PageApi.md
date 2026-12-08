<!-- Generated file — do not edit; regenerated with the SDK. -->

# PageApi — operations

Accessor: `client.PageApi` · Source: `src/AmazonIncidentManager/Api/PageApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptPage

- **Auth**: `options.Sigv4`
- **Signature**: `AcceptPage(AcceptPageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AcceptPageError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcceptPageOperationRequest` | `src/AmazonIncidentManager/Requests/PageApi/AcceptPageOperationRequest.cs` |
| `XAmzTargetAwsSystemsManagerIncidentManagerPageApi` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetAwsSystemsManagerIncidentManagerPageApi.cs` |
| `AcceptPageError` | `src/AmazonIncidentManager/Errors/AcceptPageError.cs` |

### DescribePage

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePage(DescribePageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribePageError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePageOperationRequest` | `src/AmazonIncidentManager/Requests/PageApi/DescribePageOperationRequest.cs` |
| `XAmzTargetDescribePage` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetDescribePage.cs` |
| `DescribePageError` | `src/AmazonIncidentManager/Errors/DescribePageError.cs` |

### ListPagesByContact

- **Auth**: `options.Sigv4`
- **Signature**: `ListPagesByContact(ListPagesByContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListPagesByContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPagesByContactOperationRequest` | `src/AmazonIncidentManager/Requests/PageApi/ListPagesByContactOperationRequest.cs` |
| `XAmzTargetListPagesByContact` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetListPagesByContact.cs` |
| `ListPagesByContactError` | `src/AmazonIncidentManager/Errors/ListPagesByContactError.cs` |

### ListPagesByEngagement

- **Auth**: `options.Sigv4`
- **Signature**: `ListPagesByEngagement(ListPagesByEngagementOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListPagesByEngagementError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPagesByEngagementOperationRequest` | `src/AmazonIncidentManager/Requests/PageApi/ListPagesByEngagementOperationRequest.cs` |
| `XAmzTargetListPagesByEngagement` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetListPagesByEngagement.cs` |
| `ListPagesByEngagementError` | `src/AmazonIncidentManager/Errors/ListPagesByEngagementError.cs` |

