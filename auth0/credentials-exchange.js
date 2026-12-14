exports.onExecuteCredentialsExchange = async function(event, api) {
  const body = event.request.body || {};
  if (typeof body.name === "string") {
    api.accessToken.setCustomClaim(
      "https://ecommerce/claims/name", body.name
    );
  }
  if (typeof body.email_address === "string") {
    api.accessToken.setCustomClaim(
      "email_address", body.email_address
    );
  }
};
