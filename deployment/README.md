# UAT deployment

Push to the exact `UAT` branch to build/test and request deployment through
[mikaelarey/get-it-done.deployment](https://github.com/mikaelarey/get-it-done.deployment).
The live result is recorded in the central repository's Actions run.

- URL: https://api-uat.getitdone.com.ph/ebyahe
- IIS site/pool: getitdone-uat-ebyahe-api
- Site root: C:\inetpub\getitdone\uat\api\ebyahe
- Runner label (central repository only): getitdone-uat
- Required repository secret: UAT_DEPLOY_DISPATCH_TOKEN. See the central setup guide.

The server must have the matching x64 .NET Hosting Bundle. Runtime secrets and UAT settings live in the server-managed appsettings.UAT.json; artifacts exclude environment override files. Deployment takes this application briefly offline and restores its previous binaries on a failed probe. Database migrations performed by application startup are not rolled back by a file rollback.

Initial IIS setup and runner registration run once on the Windows server using the central setup guide. Routine deployment does not run Terraform or iisreset.

## Gateway access in hosted environments

UAT and Production require server-managed `Gateway:SharedSecret` and the managed
loopback binding (UAT 5103, Production 6103). ARR supplies the credential; frontend clients must never know it.
The gateway host is `api-uat.getitdone.com.ph` in UAT and `api.getitdone.com.ph`
in Production, with the `/ebyahe` service prefix. JWT/role policies remain active.
Direct or forged backend calls return 403; missing runtime credentials stop startup.
Development/testing remains standalone. UAT schemas are at
`/ebyahe/openapi/v1.json` through the gateway. Production exposes no schema/UI.

Prepare the server **before merging/deploying this change** using the central
[gateway rollout](https://github.com/mikaelarey/get-it-done.deployment/blob/feat/gateway-only-access/docs/gateway-only-access.md).
Keep the server-managed runtime override and its existing database/integration settings.
