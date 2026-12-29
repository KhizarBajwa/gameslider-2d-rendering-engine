#pragma once
#include<Windows.h>
#include<SDL.h>
#include<glew.h>
#include<wglew.h>

enum class GameState{PLAY,EXIT};


class MainGame
{
public:
	MainGame();
	~MainGame();

	void run();
	

private:
	void gameLoop();
	void processInput();
	void initSystems();
	SDL_Window* _window;
	int _screenWith;
	int _screenHeight;
	GameState _gameState;




};

