<!-- Generated file — do not edit; regenerated with the SDK. -->

# EngagementApi — operations

Accessor: `client.EngagementApi` · Source: `src/AmazonIncidentManager/Api/EngagementApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeEngagement

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEngagement(DescribeEngagementOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeEngagementError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEngagementOperationRequest` | `src/AmazonIncidentManager/Requests/EngagementApi/DescribeEngagementOperationRequest.cs` |
| `XAmzTargetAwsSystemsManagerIncidentManagerEngagementApi` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetAwsSystemsManagerIncidentManagerEngagementApi.cs` |
| `DescribeEngagementError` | `src/AmazonIncidentManager/Errors/DescribeEngagementError.cs` |

### ListEngagements

- **Auth**: `options.Sigv4`
- **Signature**: `ListEngagements(ListEngagementsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListEngagementsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEngagementsOperationRequest` | `src/AmazonIncidentManager/Requests/EngagementApi/ListEngagementsOperationRequest.cs` |
| `XAmzTargetListEngagements` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetListEngagements.cs` |
| `ListEngagementsError` | `src/AmazonIncidentManager/Errors/ListEngagementsError.cs` |

### StartEngagement

- **Auth**: `options.Sigv4`
- **Signature**: `StartEngagement(StartEngagementOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartEngagementError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartEngagementOperationRequest` | `src/AmazonIncidentManager/Requests/EngagementApi/StartEngagementOperationRequest.cs` |
| `XAmzTargetStartEngagement` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetStartEngagement.cs` |
| `StartEngagementError` | `src/AmazonIncidentManager/Errors/StartEngagementError.cs` |

### StopEngagement

- **Auth**: `options.Sigv4`
- **Signature**: `StopEngagement(StopEngagementOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StopEngagementError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopEngagementOperationRequest` | `src/AmazonIncidentManager/Requests/EngagementApi/StopEngagementOperationRequest.cs` |
| `XAmzTargetStopEngagement` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetStopEngagement.cs` |
| `StopEngagementError` | `src/AmazonIncidentManager/Errors/StopEngagementError.cs` |

