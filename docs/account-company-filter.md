# Account directory company filter

`GET /api/admin/account-companies` reads current company `{id,name}` options from
`Partners`, sorted by display name then ID. Pending applications do not create
options; seeded and legacy partner records remain available.

`GET /api/admin/account-companies/{id}/account-ids` returns the distinct external
account subjects of the company's owner and active `PartnerUsers` memberships.
An owner without a membership is included. Inactive members and members of other
companies are excluded; unknown IDs return an empty array. These are read-only
queries and require no migration.

Both endpoints require an authenticated eByahe-audience access token with
`get-it-done-web/admin` and `get-it-done-account-api/account.read`. They do not
require partner review or management access. Responses disable caching. Account
calls these endpoints with the administrator's token and intersects subjects with
its persisted Partner role before search, count and pagination. The browser does
not submit or receive the membership subject array through Account's lookup API.

Deploy these endpoints before the Account API and Account MFE company dropdown.
Account reuses its existing `PartnerMemberships:BaseUrl`; no new database or
service credential configuration is needed. If that lookup fails, Account returns
503 rather than silently ignoring a selected company.

Validation: `AccountCompaniesReadDatabaseNamesAndDistinctOwnersAndActiveMembersWithAccountReadPermission`
uses an isolated SQL Server test database and checks company names, owner/member
deduplication, inactive membership exclusion, role requirements and anonymous denial.
