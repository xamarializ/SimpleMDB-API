 CREATE DATABASE IF NOT EXISTS simplemdb;
 USE simplemdb;

CREATE TABLE IF NOT EXISTS Actor
    (
        id INT AUTO_INCREMENT PRIMARY KEY,
        firstname VARCHAR(64) CHARACTER SET utf8mb4 NOT NULL,
        lastname VARCHAR(64) CHARACTER SET utf8mb4 NOT NULL,
        bio VARCHAR(4096) CHARACTER SET utf8mb4,
        rating FLOAT
    );
                    

CREATE TABLE IF NOT EXISTS Movie
    (
        id INT AUTO_INCREMENT PRIMARY KEY,
        title VARCHAR(255) NOT NULL,
        year INT NOT NULL,
        description TEXT,
        rating FLOAT
    );

CREATE TABLE IF NOT EXISTS ActorMovies (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ActorId INT NOT NULL,
    MovieId INT NOT NULL,
    Rolename VARCHAR(64) NOT NULL,
    CONSTRAINT fk_actor FOREIGN KEY (ActorId) REFERENCES Actor(id) ON DELETE CASCADE,
    CONSTRAINT fk_movie FOREIGN KEY (MovieId) REFERENCES Movie(id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS Users 
(
    id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(64) CHARACTER SET utf8mb4 NOT NULL UNIQUE,
    password VARCHAR(255) CHARACTER SET utf8mb4 NOT NULL,
    role ENUM('admin','editor','user','viewer') NOT NULL,
    rating FLOAT DEFAULT 0
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

