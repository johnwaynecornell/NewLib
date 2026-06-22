/*
 * Sampler.cpp
 *
 *  Created on: Jun 4, 2016
 *      Author: john
 */
#include "GLStub.h"

uint GenSampler(void)
{
	uint s;

	glGenSamplers(1, &s);

	return s;
}

void SamplerSetFiltering(uint uiSampler, int a_Mag, int a_Min)
{
	// Set magnification filter

	glSamplerParameteri(uiSampler, GL_TEXTURE_MAG_FILTER, a_Mag);
	glSamplerParameteri(uiSampler, GL_TEXTURE_MIN_FILTER, a_Min);
}

void BindTexture(uint Texture, uint uiSampler)
{

	glActiveTexture(Texture + GL_TEXTURE0);
	glBindTexture(GL_TEXTURE_2D, Texture);
	glBindSampler(Texture, uiSampler);
}

void BindTexture3D(uint Texture, uint uiSampler)
{

    glActiveTexture(Texture + GL_TEXTURE0);
    glBindTexture(GL_TEXTURE_3D, Texture);
    glBindSampler(Texture, uiSampler);
}


void DeleteSampler(uint uiSampler)
{
	glDeleteSamplers(1, &uiSampler);
}

void SamplerUniform(uint uiSampler, uint Program, char *Variable)
{
	int L = glGetUniformLocation(Program, Variable);
	glUniform1i(L, uiSampler-1);
}

int UniformLocation(uint Program, char *Parameter)
{
	return glGetUniformLocation(Program, Parameter);
}

int AttributeLocation(uint Program, char *Parameter)
{
	return glGetAttribLocation(Program, Parameter);
}

