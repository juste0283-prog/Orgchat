-- Données migrées depuis SQLite vers PostgreSQL
SET session_replication_role = replica;

-- Table Organizations: 1 lignes
INSERT INTO "Organizations" ("Id", "Name", "LogoPath", "Email", "Phone", "Address", "IsActive", "SettingsJson", "CreatedAt") VALUES
  (1, 'Organisation principale', NULL, NULL, NULL, NULL, true, NULL, '2026-01-01 00:00:00')
;

-- Table Roles: 5 lignes
INSERT INTO "Roles" ("Id", "Key", "Name", "Description", "IsSystem") VALUES
  (1, 'SuperAdmin', 'Super administrateur', 'Administration globale de la plateforme.', true),
  (2, 'OrgAdmin', 'Administrateur d''organisation', 'Gestion des utilisateurs, départements et paramètres de son organisation.', true),
  (3, 'Supervisor', 'Superviseur', 'Tableau de bord de supervision, statistiques et rapports (métadonnées uniquement).', true),
  (4, 'DepartmentManager', 'Responsable de département', 'Gestion des membres et suivi de l''activité de son département.', true),
  (5, 'User', 'Utilisateur', 'Accès à la messagerie et à son profil.', true)
;

-- Table Users: 11 lignes
INSERT INTO "Users" ("Id", "Username", "Email", "DisplayName", "PasswordHash", "IsActive", "OrganizationId", "FirstName", "LastName", "JobTitle", "DepartmentId", "Status", "SuspendedUntil", "SuspensionReason", "MustChangePassword", "ActivatedAt", "LastLoginAt", "CreatedAt") VALUES
  (1, 'superAdmin', 'superadmin@orgchat.local', 'Super Administrateur', 'Pau2VgAibrafjJyOEkRvtbzIGznUpKYXLbxrZMw37gDaLGqqFAUJYA3ESgh9G7Pz', true, 1, 'Super', 'Administrateur', 'Administrateur plateforme', NULL, 1, NULL, NULL, false, '2026-11-11 22:12:07.9555166', '2026-11-12 02:34:11.5842274', '2026-11-11 22:12:07.9555166'),
  (2, 'deleted_2', 'deleted_2@invalid.local', 'Compte supprimé', '4rP1tZlEhZaRmZkhhYV5vVLtbrIPIG6tUtxHaTX08LMb9P0/IXyeqxv0eIixBgqs', false, 1, 'juste', 'arnauld', 'etudiant', NULL, 3, NULL, NULL, true, NULL, NULL, '2026-11-11 22:29:50.3547873'),
  (3, 'deleted_3', 'deleted_3@invalid.local', 'Compte supprimé', 'qn10HAb5WTEaStDWbs2EQxXz5TqlmXEZiy+p12j19NRsaaqKz86LAM+n+FwaZG6E', true, 1, 'juste', 'arnauld', 'etudiant', NULL, 1, NULL, NULL, false, '2026-11-11 22:30:32.322003', NULL, '2026-11-11 22:30:32.3220037'),
  (4, 'juste.juste', 'arnauld2006@gmail.com', 'juste juste', 'sd+5Snyl5+jhDBAz4T7P7J87luVtBK5q46cXyHs8sGS/Tw1e66KEu4oJxWQlfp/5', true, 1, 'juste', 'juste', 'technicien radiocom', NULL, 1, NULL, NULL, false, '2026-11-11 22:54:16.4799325', '2026-11-12 02:27:51.1761401', '2026-11-11 22:51:49.132229'),
  (5, 'arnauld.wembou', 'ddd@12gmail.com', 'arnauld wembou', 'AA/B4zTyHsw4qw1RlZEsd8513jEncvMczD8NXsoTnvBh6v0kwrIMO/rQ49/aUE0w', true, 1, 'arnauld', 'wembou', 'ing.telecom', NULL, 1, NULL, NULL, false, '2026-11-11 23:11:16.028226', '2026-11-12 11:50:06.0479538', '2026-11-11 23:09:49.3559088'),
  (6, 'awalou.sadou', 'awalou3@gmail.com', 'awalou sadou', 'BmhQeCfqg138c9J1RnWgc5sYJk1E1XSmkzh66SyWzAVsI5VbvvPs5CIrOjCuSEu2', true, 1, 'awalou', 'sadou', 'ing', NULL, 1, NULL, NULL, false, '2026-11-11 23:19:21.7918776', '2026-11-11 23:43:44.6915311', '2026-11-11 23:17:01.091033'),
  (7, 'deleted_7', 'deleted_7@invalid.local', 'Compte supprimé', 'zUCltVL5S6YSZrehABEop3K95r4wpVLf1nX7aUIteOXGw47bTHm/TjTjaJY3ZFjT', true, 1, 'Test', 'Supervisor', '', NULL, 1, NULL, NULL, false, '2026-11-11 23:27:05.4815396', NULL, '2026-11-11 23:27:05.4816061'),
  (8, 'deleted_8', 'deleted_8@invalid.local', 'Compte supprimé', 'z+FP3wxn+xG6aJh8+hOqAbFZiDHrmAlvkkBEYG39BoX2szW6Sd8lJE3sUXU5wrSF', false, 1, 'Test', 'Supervisor', '', NULL, 3, NULL, NULL, false, '2026-11-11 23:30:07.1426161', NULL, '2026-11-11 23:30:07.1426801'),
  (9, 'deleted_9', 'deleted_9@invalid.local', 'Compte supprimé', 'LEsKqeewdEvB22lI4rRK8dO+pn7UIhQncghD1IMRVuIshlbRvKs8qsJnibFqlWXQ', false, 1, 'Role', 'Supervisor', '', NULL, 3, NULL, NULL, false, '2026-11-11 23:32:37.3788346', NULL, '2026-11-11 23:32:37.3789037'),
  (10, 'deleted_10', 'deleted_10@invalid.local', 'Compte supprimé', 'gQF6omtUAgrP4hNCpckRPHgU4Xf2x8mvlbNo4g8fVtC0TCE6ddupf6uooFYBBloX', false, 1, 'Role', 'Manager', '', NULL, 3, NULL, NULL, false, '2026-11-11 23:32:37.6189583', NULL, '2026-11-11 23:32:37.6189589'),
  (11, 'tatiana.tatiana', 'tati123@gmail.com', 'tatiana tatiana', 'wyS/JGooopori44MKo9rHnq6rcAUG+y8AKdRNBgQzlohWkAcfZSqZGurdO9PsS/B', true, 1, 'tatiana', 'tatiana', 'ing', NULL, 1, NULL, NULL, false, '2026-11-11 23:49:57.5604659', '2026-11-12 11:53:16.0974486', '2026-11-11 23:49:08.0837527')
;

-- Table Departments: 2 lignes
INSERT INTO "Departments" ("Id", "OrganizationId", "Name", "Description", "IsActive", "ManagerUserId", "CreatedAt") VALUES
  (1, 1, 'itt3IR', 'etudiants de sup''ptic troisieme annee informatique et reseau', true, 6, '2026-11-11 23:18:08.3752273'),
  (2, 1, 'burglar', 'les stagiaires de camtel', true, 4, '2026-11-12 02:24:33.9662215')
;

-- Table DepartmentMembers: 7 lignes
INSERT INTO "DepartmentMembers" ("Id", "DepartmentId", "UserId", "IsPrimary", "JoinedAt", "CreatedAt") VALUES
  (1, 1, 5, false, '2026-11-11 23:45:50.5745215', '2026-11-11 23:45:50.5743384'),
  (2, 1, 6, false, '2026-11-11 23:45:54.3254549', '2026-11-11 23:45:54.3254539'),
  (3, 1, 4, false, '2026-11-11 23:46:20.1502062', '2026-11-11 23:46:20.1502054'),
  (4, 2, 5, false, '2026-11-12 02:24:38.6326751', '2026-11-12 02:24:38.6313644'),
  (5, 2, 6, false, '2026-11-12 02:24:39.8181903', '2026-11-12 02:24:39.8181883'),
  (6, 2, 10, false, '2026-11-12 02:24:42.6895884', '2026-11-12 02:24:42.6895866'),
  (7, 2, 11, false, '2026-11-12 02:24:52.3134433', '2026-11-12 02:24:52.3134408')
;

-- Table Conversations: 4 lignes
INSERT INTO "Conversations" ("Id", "Title", "Type", "CreatedById", "CreatedAt") VALUES
  (1, NULL, 1, 4, '2026-11-11 22:54:38.7109049'),
  (2, NULL, 1, 1, '2026-11-12 02:22:01.8849001'),
  (3, NULL, 1, 5, '2026-11-12 11:54:50.2855556'),
  (4, NULL, 1, 11, '2026-11-12 12:04:19.6818248')
;

-- Table ConversationParticipants: 8 lignes
INSERT INTO "ConversationParticipants" ("Id", "ConversationId", "UserId", "JoinedAt", "LastReadAt", "IsGroupAdmin", "CreatedAt") VALUES
  (1, 1, 1, '2026-11-11 22:54:38.7627999', '2026-11-12 02:29:25.283264', false, '2026-11-11 22:54:38.7627'),
  (2, 1, 4, '2026-11-11 22:54:38.7767006', '2026-11-11 22:56:23.1089757', false, '2026-11-11 22:54:38.7767002'),
  (3, 2, 11, '2026-11-12 02:22:01.9059581', '2026-11-12 11:54:30.289865', false, '2026-11-12 02:22:01.9055861'),
  (4, 2, 1, '2026-11-12 02:22:01.9136286', NULL, false, '2026-11-12 02:22:01.9136278'),
  (5, 3, 11, '2026-11-12 11:54:50.3050338', '2026-11-12 12:04:22.4307218', false, '2026-11-12 11:54:50.3048735'),
  (6, 3, 5, '2026-11-12 11:54:50.3074059', NULL, false, '2026-11-12 11:54:50.3074055'),
  (7, 4, 5, '2026-11-12 12:04:19.6963921', NULL, false, '2026-11-12 12:04:19.6963913'),
  (8, 4, 11, '2026-11-12 12:04:19.696502', NULL, false, '2026-11-12 12:04:19.6965019')
;

-- Table Messages: 6 lignes
INSERT INTO "Messages" ("Id", "ConversationId", "SenderId", "Content", "EditedAt", "IsDeleted", "DeletedAt", "CreatedAt") VALUES
  (1, 1, 4, 'salut monsieur c''est arnauld', NULL, false, NULL, '2026-11-11 22:54:54.4515524'),
  (2, 1, 1, 'oui mon petit c''est comment?', NULL, false, NULL, '2026-11-11 22:55:37.138399'),
  (3, 2, 1, 'salut', NULL, false, NULL, '2026-11-12 02:22:11.0247856'),
  (4, 1, 4, 'okay boss', NULL, false, NULL, '2026-11-12 02:28:07.988182'),
  (5, 3, 5, 'sa', NULL, false, NULL, '2026-11-12 11:54:55.3562815'),
  (6, 2, 11, 'coucou chou', '2026-11-12 12:10:58.7700151', false, NULL, '2026-11-12 11:55:06.042511')
;

-- Table Notifications: 6 lignes
INSERT INTO "Notifications" ("Id", "UserId", "Type", "Payload", "ReadAt", "CreatedAt") VALUES
  (1, 1, 'Message', '{"conversationId":1,"messageId":1,"senderId":4,"senderName":"juste juste","conversationTitle":"juste juste","preview":"salut monsieur c\u0027est arnauld"}', '2026-11-11 22:55:16.8467477', '2026-11-11 22:54:54.4515524'),
  (2, 4, 'Message', '{"conversationId":1,"messageId":2,"senderId":1,"senderName":"Super Administrateur","conversationTitle":"Super Administrateur","preview":"oui mon petit c\u0027est comment?"}', '2026-11-11 22:56:23.1089757', '2026-11-11 22:55:37.138399'),
  (3, 11, 'Message', '{"conversationId":2,"messageId":3,"senderId":1,"senderName":"Super Administrateur","conversationTitle":"Super Administrateur","preview":"salut"}', '2026-11-12 11:54:30.289865', '2026-11-12 02:22:11.0247856'),
  (4, 1, 'Message', '{"conversationId":1,"messageId":4,"senderId":4,"senderName":"juste juste","conversationTitle":"juste juste","preview":"okay boss"}', '2026-11-12 02:29:25.283264', '2026-11-12 02:28:07.988182'),
  (5, 11, 'Message', '{"conversationId":3,"messageId":5,"senderId":5,"senderName":"arnauld wembou","conversationTitle":"arnauld wembou","preview":"sa"}', '2026-11-12 12:04:22.4307218', '2026-11-12 11:54:55.3562815'),
  (6, 1, 'Message', '{"conversationId":2,"messageId":6,"senderId":11,"senderName":"tatiana tatiana","conversationTitle":"tatiana tatiana","preview":"yes"}', NULL, '2026-11-12 11:55:06.042511')
;

-- Table UserRoles: 9 lignes
INSERT INTO "UserRoles" ("Id", "UserId", "RoleId", "OrganizationId", "CreatedAt") VALUES
  (1, 1, 1, 1, '2026-11-11 22:12:08.9126977'),
  (2, 4, 5, 1, '2026-11-11 22:51:49.1585841'),
  (3, 5, 2, 1, '2026-11-11 23:11:56.9133601'),
  (4, 9, 5, 1, '2026-11-11 23:32:37.4044227'),
  (5, 9, 3, 1, '2026-11-11 23:32:37.4252513'),
  (6, 10, 5, 1, '2026-11-11 23:32:37.6239769'),
  (7, 10, 4, 1, '2026-11-11 23:32:37.6265247'),
  (8, 11, 5, 1, '2026-11-11 23:49:08.1011947'),
  (9, 11, 3, 1, '2026-11-11 23:49:08.114805')
;

-- Table UserActivities: 30 lignes
INSERT INTO "UserActivities" ("Id", "UserId", "Type", "Details", "IpAddress", "UserAgent", "CreatedAt") VALUES
  (1, 1, 'Login', NULL, '127.0.0.1', '', '2026-11-11 22:28:06.2343103'),
  (2, 1, 'Login', NULL, '127.0.0.1', '', '2026-11-11 22:48:44.6734527'),
  (3, 4, 'AccountActivated', NULL, '127.0.0.1', '', '2026-11-11 22:54:16.4839767'),
  (4, 4, 'Login', NULL, '127.0.0.1', '', '2026-11-11 23:08:03.0468374'),
  (5, 1, 'Login', NULL, '127.0.0.1', '', '2026-11-11 23:08:47.0062046'),
  (6, 5, 'AccountActivated', NULL, '127.0.0.1', '', '2026-11-11 23:11:16.0308999'),
  (7, 5, 'Login', NULL, '127.0.0.1', '', '2026-11-11 23:12:55.2565091'),
  (8, 6, 'AccountActivated', NULL, '127.0.0.1', '', '2026-11-11 23:19:21.796781'),
  (9, 6, 'Login', NULL, '127.0.0.1', '', '2026-11-11 23:20:13.0515462'),
  (10, 1, 'Login', NULL, '127.0.0.1', 'Mozilla/5.0 (Windows NT; Windows NT 10.0; fr-FR) WindowsPowerShell/5.1.19041.6456', '2026-11-11 23:26:10.1518468'),
  (11, 1, 'Login', NULL, '::1', 'Mozilla/5.0 (Windows NT; Windows NT 10.0; fr-FR) WindowsPowerShell/5.1.19041.6456', '2026-11-11 23:27:05.1427537'),
  (12, 1, 'Login', NULL, '::1', 'Mozilla/5.0 (Windows NT; Windows NT 10.0; fr-FR) WindowsPowerShell/5.1.19041.6456', '2026-11-11 23:30:06.8509589'),
  (13, 1, 'Login', NULL, '::1', 'Mozilla/5.0 (Windows NT; Windows NT 10.0; fr-FR) WindowsPowerShell/5.1.19041.6456', '2026-11-11 23:32:37.0209326'),
  (14, 6, 'Login', NULL, '127.0.0.1', '', '2026-11-11 23:43:44.7659858'),
  (15, 1, 'Login', NULL, '127.0.0.1', '', '2026-11-11 23:45:17.2938293'),
  (16, 11, 'AccountActivated', NULL, '127.0.0.1', '', '2026-11-11 23:49:57.5693024'),
  (17, 5, 'Login', NULL, '127.0.0.1', '', '2026-11-11 23:54:29.6178962'),
  (18, 1, 'Login', NULL, '127.0.0.1', '', '2026-11-12 00:25:44.2255942'),
  (19, 5, 'Login', NULL, '127.0.0.1', '', '2026-11-12 00:27:19.8092832'),
  (20, 1, 'LoginFailed', 'Mot de passe incorrect.', '127.0.0.1', '', '2026-11-12 02:21:07.4378923'),
  (21, 1, 'Login', NULL, '127.0.0.1', '', '2026-11-12 02:21:28.2099078'),
  (22, 11, 'Login', NULL, '127.0.0.1', '', '2026-11-12 02:23:02.43633'),
  (23, 5, 'Login', NULL, '127.0.0.1', '', '2026-11-12 02:26:47.8155978'),
  (24, 4, 'Login', NULL, '127.0.0.1', '', '2026-11-12 02:27:51.2005784'),
  (25, 1, 'LoginFailed', 'Mot de passe incorrect.', '127.0.0.1', '', '2026-11-12 02:33:59.0500685'),
  (26, 1, 'Login', NULL, '127.0.0.1', '', '2026-11-12 02:34:11.5931496'),
  (27, 1, 'LoginFailed', 'Mot de passe incorrect.', '127.0.0.1', '', '2026-11-12 11:49:05.506206'),
  (28, 1, 'LoginFailed', 'Mot de passe incorrect.', '127.0.0.1', '', '2026-11-12 11:49:38.7304015'),
  (29, 5, 'Login', NULL, '127.0.0.1', '', '2026-11-12 11:50:06.0804305'),
  (30, 11, 'Login', NULL, '127.0.0.1', '', '2026-11-12 11:53:16.1041624')
;

-- Table Sessions: 8 lignes
INSERT INTO "Sessions" ("Id", "UserId", "TokenId", "ExpiresAt", "RevokedAt", "IpAddress", "UserAgent", "LastSeenAt", "CreatedAt") VALUES
  (8, 6, '249cc4772a6e4fa1adcb0e6e006d25f5', '2026-11-12 01:19:21.7982671', NULL, '127.0.0.1', '', '2026-11-11 23:19:21.7982663', '2026-11-11 23:19:21.7982667'),
  (9, 6, '9518e81c713d4e8297a611de1ab09009', '2026-11-12 01:20:13.0385635', NULL, '127.0.0.1', '', '2026-11-11 23:20:13.0385629', '2026-11-11 23:20:13.0385632'),
  (14, 6, 'b36cb638fdc945e280f79dfd8ee21867', '2026-11-12 01:43:44.6508037', NULL, '127.0.0.1', '', '2026-11-11 23:43:44.6506996', '2026-11-11 23:43:44.6506998'),
  (20, 1, '1904703953734932981bc36f373fbb23', '2026-11-12 04:21:28.1170238', NULL, '127.0.0.1', '', '2026-11-12 02:21:28.1167213', '2026-11-12 02:21:28.1167216'),
  (23, 4, '0b2837aa0d9847b68aa7a423e55e9aa9', '2026-11-12 04:27:51.1759114', NULL, '127.0.0.1', '', '2026-11-12 02:27:51.1759098', '2026-11-12 02:27:51.1759101'),
  (24, 1, '973758767f984b938f9e858d8c20cf4d', '2026-11-12 04:34:11.5836993', NULL, '127.0.0.1', '', '2026-11-12 02:34:11.583698', '2026-11-12 02:34:11.5836982'),
  (25, 5, 'aa3ea6ebdf7a48aab0ed4a2e493a6750', '2026-11-12 13:50:06.0458821', NULL, '127.0.0.1', '', '2026-11-12 11:50:06.0457613', '2026-11-12 11:50:06.0457614'),
  (26, 11, 'a28dd03a86f44143ba7eb87d0fb86d51', '2026-11-12 13:53:16.0972735', NULL, '127.0.0.1', '', '2026-11-12 11:53:16.097273', '2026-11-12 11:53:16.0972732')
;

-- Table Invitations: 5 lignes
INSERT INTO "Invitations" ("Id", "UserId", "Type", "TokenHash", "ExpiresAt", "UsedAt", "UsedByIp", "CreatedByUserId", "CreatedAt") VALUES
  (1, 2, 1, 'a21b9de1c22c5e2a96c4764e3eb9633397e5b1244e26eaa30609e7c4dacdbd73', '2026-11-14 22:48:59.5518698', NULL, NULL, 1, '2026-11-11 22:48:59.5517186'),
  (2, 4, 1, 'cdc7b2b82792efe9c0e0a43c498a8c944b2d8ed86b58634bd975db411d39e8fd', '2026-11-14 22:51:49.1709341', '2026-11-11 22:54:16.3902527', '127.0.0.1', 1, '2026-11-11 22:51:49.1709339'),
  (3, 5, 1, 'c48f94149605775501be2056d3bb0251b766fc0f4f6cf2c336dcfeaa7ccaf052', '2026-11-14 23:10:24.318815', '2026-11-11 23:11:15.9391879', '127.0.0.1', 1, '2026-11-11 23:10:24.3188146'),
  (4, 6, 1, '923a43df6e90cb4319811cc4c118c2e252aa0a2e5133b60bfa4654c22e7bf8f6', '2026-11-14 23:18:45.0971543', '2026-11-11 23:19:21.5991039', '127.0.0.1', 1, '2026-11-11 23:18:45.0971539'),
  (5, 11, 1, 'b0121f59c93f447fff647cbcd01d313fba1cfc209853b9336d07145b7943be67', '2026-11-14 23:49:08.1331639', '2026-11-11 23:49:57.4701348', '127.0.0.1', 1, '2026-11-11 23:49:08.1330095')
;

-- Table AuditLogs: 58 lignes
INSERT INTO "AuditLogs" ("Id", "ActorUserId", "Action", "EntityType", "EntityId", "Details", "Result", "IpAddress", "UserAgent", "CreatedAt") VALUES
  (1, 1, 'LoggedIn', 'User', '1', NULL, 'Success', '127.0.0.1', '', '2026-11-11 22:28:06.2018938'),
  (2, 1, 'LoggedIn', 'User', '1', NULL, 'Success', '127.0.0.1', '', '2026-11-11 22:48:44.6386067'),
  (3, 1, 'AccountCreated', 'User', '2', 'Invitation d''activation réémise', 'Success', '127.0.0.1', '', '2026-11-11 22:48:59.5927557'),
  (4, 1, 'AccountDeleted', 'User', '2', 'Compte anonymisé, désactivé', 'Success', '127.0.0.1', '', '2026-11-11 22:49:15.0284432'),
  (5, 1, 'AccountDeleted', 'User', '3', 'Compte anonymisé, désactivé', 'Success', '127.0.0.1', '', '2026-11-11 22:49:27.1155994'),
  (6, 1, 'AccountCreated', 'User', '4', 'Rôle : User (invitation d''activation)', 'Success', '127.0.0.1', '', '2026-11-11 22:51:49.1745151'),
  (7, 4, 'AccountActivated', 'User', '4', 'Activation première connexion', 'Success', '127.0.0.1', '', '2026-11-11 22:54:16.4820051'),
  (8, 4, 'LoggedIn', 'User', '4', NULL, 'Success', '127.0.0.1', '', '2026-11-11 23:08:03.0449616'),
  (9, 1, 'LoggedIn', 'User', '1', NULL, 'Success', '127.0.0.1', '', '2026-11-11 23:08:46.999543'),
  (10, 1, 'AccountCreated', 'User', '5', 'Invitation d''activation réémise', 'Success', '127.0.0.1', '', '2026-11-11 23:10:24.3260907'),
  (11, 5, 'AccountActivated', 'User', '5', 'Activation première connexion', 'Success', '127.0.0.1', '', '2026-11-11 23:11:16.0294484'),
  (12, 1, 'AccountUpdated', 'User', '5', 'Rôle modifié : User → OrgAdmin', 'Success', '127.0.0.1', '', '2026-11-11 23:11:56.9171768'),
  (13, 5, 'LoggedIn', 'User', '5', NULL, 'Success', '127.0.0.1', '', '2026-11-11 23:12:55.2548183'),
  (14, 1, 'DepartmentCreated', 'Department', '1', 'Département « itt3IR » — etudiants de sup''ptic troisieme annee informatique et reseau', 'Success', '127.0.0.1', '', '2026-11-11 23:18:08.4125089'),
  (15, 1, 'AccountCreated', 'User', '6', 'Invitation d''activation réémise', 'Success', '127.0.0.1', '', '2026-11-11 23:18:45.1019263'),
  (16, 6, 'AccountActivated', 'User', '6', 'Activation première connexion', 'Success', '127.0.0.1', '', '2026-11-11 23:19:21.7953179'),
  (17, 6, 'LoggedIn', 'User', '6', NULL, 'Success', '127.0.0.1', '', '2026-11-11 23:20:13.0446765'),
  (18, 1, 'LoggedIn', 'User', '1', NULL, 'Success', '127.0.0.1', 'Mozilla/5.0 (Windows NT; Windows NT 10.0; fr-FR) WindowsPowerShell/5.1.19041.6456', '2026-11-11 23:26:10.1503054'),
  (19, 1, 'LoggedIn', 'User', '1', NULL, 'Success', '::1', 'Mozilla/5.0 (Windows NT; Windows NT 10.0; fr-FR) WindowsPowerShell/5.1.19041.6456', '2026-11-11 23:27:05.1102406'),
  (20, 1, 'LoggedIn', 'User', '1', NULL, 'Success', '::1', 'Mozilla/5.0 (Windows NT; Windows NT 10.0; fr-FR) WindowsPowerShell/5.1.19041.6456', '2026-11-11 23:30:06.8217441'),
  (21, 1, 'LoggedIn', 'User', '1', NULL, 'Success', '::1', 'Mozilla/5.0 (Windows NT; Windows NT 10.0; fr-FR) WindowsPowerShell/5.1.19041.6456', '2026-11-11 23:32:36.9804656'),
  (22, 1, 'AccountCreated', 'User', '9', 'Rôle : Supervisor (création directe)', 'Success', '::1', 'Mozilla/5.0 (Windows NT; Windows NT 10.0; fr-FR) WindowsPowerShell/5.1.19041.6456', '2026-11-11 23:32:37.4354171'),
  (23, 1, 'AccountCreated', 'User', '10', 'Rôle : DepartmentManager (création directe)', 'Success', '::1', 'Mozilla/5.0 (Windows NT; Windows NT 10.0; fr-FR) WindowsPowerShell/5.1.19041.6456', '2026-11-11 23:32:37.6300727'),
  (24, 6, 'LoggedIn', 'User', '6', NULL, 'Success', '127.0.0.1', '', '2026-11-11 23:43:44.7318425'),
  (25, 1, 'LoggedIn', 'User', '1', NULL, 'Success', '127.0.0.1', '', '2026-11-11 23:45:17.2868562'),
  (26, 1, 'DepartmentMemberAdded', 'DepartmentMember', '5→1', 'arnauld wembou affecté à « itt3IR »', 'Success', '127.0.0.1', '', '2026-11-11 23:45:50.6064006'),
  (27, 1, 'DepartmentMemberAdded', 'DepartmentMember', '6→1', 'awalou sadou affecté à « itt3IR »', 'Success', '127.0.0.1', '', '2026-11-11 23:45:54.3303686'),
  (28, 1, 'DepartmentMemberAdded', 'DepartmentMember', '4→1', 'juste juste affecté à « itt3IR »', 'Success', '127.0.0.1', '', '2026-11-11 23:46:20.1585427'),
  (29, 1, 'AccountDeleted', 'User', '9', 'Compte anonymisé, désactivé', 'Success', '127.0.0.1', '', '2026-11-11 23:47:00.9362339'),
  (30, 1, 'AccountDeleted', 'User', '8', 'Compte anonymisé, désactivé', 'Success', '127.0.0.1', '', '2026-11-11 23:47:21.8575157'),
  (31, 1, 'AccountDeleted', 'User', '7', 'Compte anonymisé, désactivé', 'Success', '127.0.0.1', '', '2026-11-11 23:47:29.8049836'),
  (32, 1, 'AccountDeleted', 'User', '3', 'Compte anonymisé, désactivé', 'Success', '127.0.0.1', '', '2026-11-11 23:47:38.9916517'),
  (33, 1, 'AccountDeleted', 'User', '10', 'Compte anonymisé, désactivé', 'Success', '127.0.0.1', '', '2026-11-11 23:47:53.2612875'),
  (34, 1, 'AccountDeleted', 'User', '2', 'Compte anonymisé, désactivé', 'Success', '127.0.0.1', '', '2026-11-11 23:48:06.0681962'),
  (35, 1, 'AccountCreated', 'User', '11', 'Rôle : Supervisor (invitation d''activation)', 'Success', '127.0.0.1', '', '2026-11-11 23:49:08.161439'),
  (36, 11, 'AccountActivated', 'User', '11', 'Activation première connexion', 'Success', '127.0.0.1', '', '2026-11-11 23:49:57.5627691'),
  (37, 5, 'LoggedIn', 'User', '5', NULL, 'Success', '127.0.0.1', '', '2026-11-11 23:54:29.6154464'),
  (38, 1, 'LoggedIn', 'User', '1', NULL, 'Success', '127.0.0.1', '', '2026-11-12 00:25:44.16567'),
  (39, 5, 'LoggedIn', 'User', '5', NULL, 'Success', '127.0.0.1', '', '2026-11-12 00:27:19.8038203'),
  (40, 1, 'LoginFailed', 'User', '1', 'Mot de passe incorrect.', 'Denied', '127.0.0.1', '', '2026-11-12 02:21:07.1565725'),
  (41, 1, 'LoggedIn', 'User', '1', NULL, 'Success', '127.0.0.1', '', '2026-11-12 02:21:28.2037886'),
  (42, 11, 'LoggedIn', 'User', '11', NULL, 'Success', '127.0.0.1', '', '2026-11-12 02:23:02.4330362'),
  (43, 1, 'DepartmentCreated', 'Department', '2', 'Département « burglar » — les stagiaires de camtel', 'Success', '127.0.0.1', '', '2026-11-12 02:24:34.0093708'),
  (44, 1, 'DepartmentMemberAdded', 'DepartmentMember', '5→2', 'arnauld wembou affecté à « burglar »', 'Success', '127.0.0.1', '', '2026-11-12 02:24:38.6971796'),
  (45, 1, 'DepartmentMemberAdded', 'DepartmentMember', '6→2', 'awalou sadou affecté à « burglar »', 'Success', '127.0.0.1', '', '2026-11-12 02:24:39.8316121'),
  (46, 1, 'DepartmentMemberAdded', 'DepartmentMember', '10→2', 'Compte supprimé affecté à « burglar »', 'Success', '127.0.0.1', '', '2026-11-12 02:24:42.6971638'),
  (47, 1, 'DepartmentMemberAdded', 'DepartmentMember', '11→2', 'tatiana tatiana affecté à « burglar »', 'Success', '127.0.0.1', '', '2026-11-12 02:24:52.3223664'),
  (48, 1, 'AccountReactivated', 'User', '7', 'Compte réactivé', 'Success', '127.0.0.1', '', '2026-11-12 02:25:40.6077908'),
  (49, 1, 'AccountReactivated', 'User', '3', 'Compte réactivé', 'Success', '127.0.0.1', '', '2026-11-12 02:25:56.4526391'),
  (50, 5, 'LoggedIn', 'User', '5', NULL, 'Success', '127.0.0.1', '', '2026-11-12 02:26:47.8085532'),
  (51, 4, 'LoggedIn', 'User', '4', NULL, 'Success', '127.0.0.1', '', '2026-11-12 02:27:51.185863'),
  (52, 1, 'PasswordReset', 'User', '1', 'Changement de mot de passe personnel', 'Success', '127.0.0.1', '', '2026-11-12 02:32:58.8869738'),
  (53, 1, 'LoginFailed', 'User', '1', 'Mot de passe incorrect.', 'Denied', '127.0.0.1', '', '2026-11-12 02:33:59.0389836'),
  (54, 1, 'LoggedIn', 'User', '1', NULL, 'Success', '127.0.0.1', '', '2026-11-12 02:34:11.5906013'),
  (55, 1, 'LoginFailed', 'User', '1', 'Mot de passe incorrect.', 'Denied', '127.0.0.1', '', '2026-11-12 11:49:05.427815'),
  (56, 1, 'LoginFailed', 'User', '1', 'Mot de passe incorrect.', 'Denied', '127.0.0.1', '', '2026-11-12 11:49:38.7249677'),
  (57, 5, 'LoggedIn', 'User', '5', NULL, 'Success', '127.0.0.1', '', '2026-11-12 11:50:06.0783583'),
  (58, 11, 'LoggedIn', 'User', '11', NULL, 'Success', '127.0.0.1', '', '2026-11-12 11:53:16.1021291')
;

-- Table __EFMigrationsHistory: 2 lignes
INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion") VALUES
  ('20261111215253_InitialSqlite', '10.0.0'),
  ('20261115150615_InitialPostgres', '10.0.0')
;

SET session_replication_role = DEFAULT;

-- Réinitialiser les séquences
SELECT setval(pg_get_serial_sequence('"Organizations"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Organizations"), 1), true);
SELECT setval(pg_get_serial_sequence('"Roles"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Roles"), 1), true);
SELECT setval(pg_get_serial_sequence('"Users"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Users"), 1), true);
SELECT setval(pg_get_serial_sequence('"Departments"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Departments"), 1), true);
SELECT setval(pg_get_serial_sequence('"DepartmentMembers"', 'Id'), COALESCE((SELECT MAX("Id") FROM "DepartmentMembers"), 1), true);
SELECT setval(pg_get_serial_sequence('"Conversations"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Conversations"), 1), true);
SELECT setval(pg_get_serial_sequence('"ConversationParticipants"', 'Id'), COALESCE((SELECT MAX("Id") FROM "ConversationParticipants"), 1), true);
SELECT setval(pg_get_serial_sequence('"Messages"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Messages"), 1), true);
SELECT setval(pg_get_serial_sequence('"Notifications"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Notifications"), 1), true);
SELECT setval(pg_get_serial_sequence('"Attachments"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Attachments"), 1), true);
SELECT setval(pg_get_serial_sequence('"Calls"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Calls"), 1), true);
SELECT setval(pg_get_serial_sequence('"UserRoles"', 'Id'), COALESCE((SELECT MAX("Id") FROM "UserRoles"), 1), true);
SELECT setval(pg_get_serial_sequence('"UserActivities"', 'Id'), COALESCE((SELECT MAX("Id") FROM "UserActivities"), 1), true);
SELECT setval(pg_get_serial_sequence('"Sessions"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Sessions"), 1), true);
SELECT setval(pg_get_serial_sequence('"Invitations"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Invitations"), 1), true);
SELECT setval(pg_get_serial_sequence('"AuditLogs"', 'Id'), COALESCE((SELECT MAX("Id") FROM "AuditLogs"), 1), true);
