#include<Windows.h>
#include<SDL.h>
#include<glew.h>
#include<wglew.h>
#include "MainGame.h"
#include<iostream>



int main(int argc,char** argv){
	MainGame maingame;
	maingame.run();
	int a;
	std::cin >> a;
	return 0;
}