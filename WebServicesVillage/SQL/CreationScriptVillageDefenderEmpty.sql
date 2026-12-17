/* Creating the database */
CREATE DATABASE  IF NOT EXISTS `villagedefender`;
USE `villagedefender`;

/* Deleting all existing data table*/
DROP TABLE IF EXISTS `player_resources`;
DROP TABLE IF EXISTS `resources`;
DROP TABLE IF EXISTS `buildings`;
DROP TABLE IF EXISTS `villages`;
DROP TABLE IF EXISTS `scores`;
DROP TABLE IF EXISTS `players`;


/* Creating the player table */
CREATE TABLE `players` (
  `id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(45) NOT NULL,
  `password` varchar(128) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `name_UNIQUE` (`name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

/* Creating the village table */
CREATE TABLE `villages` (
  `id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(90) DEFAULT NULL,
  `id_player` int NOT NULL,
  `lastConnexion` DATETIME NULL,
  PRIMARY KEY (`id`),
  KEY `fk_villages_player_id_idx` (`id_player`),
  CONSTRAINT `fk_villages_player_id` FOREIGN KEY (`id_player`) REFERENCES `players` (`id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

/* Creating the buildings table */
CREATE TABLE `buildings` (
  `id` int NOT NULL AUTO_INCREMENT,
  `id_village` int NOT NULL,
  `type` varchar(45) NOT NULL,
  `hp` int DEFAULT NULL,
  `pos_x` int DEFAULT NULL,
  `pos_y` int DEFAULT NULL,
  PRIMARY KEY (`id`),
  KEY `fk_build_village_id_idx` (`id_village`),
  CONSTRAINT `fk_build_village_id` FOREIGN KEY (`id_village`) REFERENCES `villages` (`id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

/* Creating the Score table */
CREATE TABLE `scores` (
  `id` int NOT NULL AUTO_INCREMENT,
  `value` int NOT NULL,
  `id_player` int NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `id_player_UNIQUE` (`id_player`),
  CONSTRAINT `fk_scores_player_id` FOREIGN KEY (`id_player`) REFERENCES `players` (`id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

/* Creating the Resources table */
CREATE TABLE `resources` (
  `id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

/* Creating the Player_Resources table */
CREATE TABLE `player_resources` (
  `id_player` int NOT NULL,
  `id_resource` int NOT NULL,
  `quantity` int NOT NULL,
  PRIMARY KEY (`id_player`,`id_resource`),
  KEY `fk_player_resources_resource_id_idx` (`id_resource`),
  CONSTRAINT `fk_player_resources_player_id` FOREIGN KEY (`id_player`) REFERENCES `players` (`id`) ON DELETE CASCADE,
  CONSTRAINT `fk_player_resources_resource_id` FOREIGN KEY (`id_resource`) REFERENCES `resources` (`id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

/* Adding base resources */
insert into resources (name) values ("wood");
insert into resources (name) values ("stone");
insert into resources (name) values ("gold");
insert into resources (name) values ("food");
insert into resources (name) values ("iron");