# Aspire Many Spans

This repo is a minimal reproduction for dotnet/aspire#11838

## Reproduction Steps

1. Clone the repo (or use codespaces)
2. Run `aspire run`
3. Use the request in [this file](./aspireManySpans.ApiService/aspireManySpans.ApiService.http`. Or go to <http://localhost:5506/here>
4. Wait about 2m30s
5. Go to the dashboad to see the traces
6. Try to expand or collapse the span `HereActivity`.
