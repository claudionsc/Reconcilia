// Test setup file for Vitest + Angular
import { TestBed } from '@angular/core/testing';
import { BrowserModule } from '@angular/platform-browser';
import { provideZoneChangeDetection } from '@angular/core';
import { bootstrapApplication } from '@angular/platform-browser';

// Initialize Angular test environment
beforeAll(() => {
  TestBed.initTestEnvironment(
    [
      BrowserModule,
      provideZoneChangeDetection({ eventCoalescing: true })
    ],
    bootstrapApplication
  );
});

// Clean up after each test
afterEach(() => {
  TestBed.resetTestingModule();
});