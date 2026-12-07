ALTER TABLE `video_game_db`.`players_achievements` 
DROP FOREIGN KEY `fk_player_id_players_achievements`;
ALTER TABLE `video_game_db`.`players_achievements` 
ADD CONSTRAINT `fk_player_id_players_achievements`
  FOREIGN KEY (`player_id`)
  REFERENCES `video_game_db`.`players` (`id`)
  ON DELETE CASCADE;
