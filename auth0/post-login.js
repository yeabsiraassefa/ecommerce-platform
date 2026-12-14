exports.onExecutePostLogin = async function(event, api) {
  api.accessToken.setCustomClaim(
    "name", event.user.given_name || event.user.name || ""
  );
  api.accessToken.setCustomClaim(
    "email_address", event.user.email || ""
  );
};
