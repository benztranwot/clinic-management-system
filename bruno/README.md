# API requests in Bruno

This [Bruno](https://www.usebruno.com/) collection walks through the main API workflows with fictional data. Each request checks its own response. The files use Bruno's YAML format, so use Bruno 4 or later.

| Folder | What it covers |
| --- | --- |
| 1 Getting started | API health, a refused request without a token, and the signed-in account. |
| 2 Patients | Register, validate, search, and read a patient. |
| 3 Direct booking | Find open times, book, refuse a double booking, move, and cancel. |
| 4 Referral booking | Create and review a referral, then book and cancel its visit. |
| 5 Protected records | Refuse to delete a patient who has visits or referrals. |

## Run the collection

1. Start the app and load the fictional records with the [Docker Compose steps](../docs/setup.md#run-locally-with-docker-compose). Link a demo administrator as described there.
2. In Bruno, choose **Open Collection** and select this `bruno` folder.
3. Select the **Local** environment. It uses `http://localhost:8080`. Change `baseUrl` to `http://localhost:5089` if you run the API without Docker.
4. Sign in to the local app as the demo administrator. In the browser's developer tools, open **Network**, select a request to `/api/me`, and copy the value after `Bearer ` in its `Authorization` header.
5. Open the **Local** environment's settings, paste the token next to `accessToken` in the **Secrets** tab, and save.
6. Select **···** next to the collection, then **Run**. Later requests use IDs saved by earlier ones, so keep the order and leave **Run in parallel** off.

The token needs these permissions: `read:clinics`, `read:patients`, `manage:patients`, `read:providers`, `read:services`, `read:provider-services`, `read:referrals`, and `manage:referrals`.

Bruno keeps the value of a secret variable out of the collection files. Access tokens expire, so copy a new one if requests start returning 401. Never save a token in a file in this repository.

Each run adds one fictional patient, one referral, and two cancelled visits to the local database. Use it only with a local copy.
