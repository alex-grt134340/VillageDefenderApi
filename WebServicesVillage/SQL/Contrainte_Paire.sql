use video_game_db;
Alter table players_achievements add constraint players_achievement_pairs PRIMARY KEY (player_id, achievement_id);