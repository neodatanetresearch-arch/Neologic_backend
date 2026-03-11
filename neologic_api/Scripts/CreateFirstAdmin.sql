-- Promote an existing user to Admin (run after AdminSchema.sql).
-- Replace 1 with the User Id you want to make admin (e.g. your own account).

UPDATE Users SET Role = 1 WHERE Id = 1;

-- Optionally set a long subscription for the admin (not required; admins bypass subscription checks):
-- UPDATE Users SET SubscriptionEndDate = '2099-12-31 23:59:59' WHERE Id = 1;
