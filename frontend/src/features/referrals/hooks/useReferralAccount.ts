import { useAuth0 } from "@auth0/auth0-react";
import { useQuery } from "@tanstack/react-query";
import { getReferralAccount, ReferralRequestError } from "../../../api/referrals";

// Requests fail with a server error while an idle hosted database wakes up.
const wakeLimitMs = 120_000;
let firstFailureAt = 0;

function retryWhileWaking(failureCount: number, error: Error) {
  if (!(error instanceof ReferralRequestError) || error.status < 500) return false;
  if (failureCount === 0) firstFailureAt = Date.now();
  return Date.now() - firstFailureAt < wakeLimitMs;
}

export function useReferralAccount(userId?: string) {
  const { getAccessTokenSilently } = useAuth0();

  return useQuery({
    queryKey: ["referral-account", userId],
    enabled: Boolean(userId),
    queryFn: async ({ signal }) => {
      const token = await getAccessTokenSilently();
      if (!token) throw new Error("Auth0 did not return an access token.");

      const account = await getReferralAccount(token, signal);
      return { account, canCreate: account.canCreateReferrals };
    },
    retry: retryWhileWaking,
    retryDelay: 3_000,
  });
}
