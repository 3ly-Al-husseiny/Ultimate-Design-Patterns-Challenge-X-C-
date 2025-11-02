# Ultimate Design Patterns Challenge

A comprehensive C# project demonstrating the implementation of multiple design patterns working together in a cohesive message processing system.

## 🎯 Overview

This project showcases the practical application of various design patterns in a real-world scenario: processing HTTP requests through a middleware chain, formatting messages, and storing them with caching capabilities.

## 🏗️ Design Patterns Implemented

### 1. **Chain of Responsibility Pattern**
- **Implementation**: Middleware chain for request processing
- **Components**:
  - `IMiddlewareChainHandler` interface
  - `AuthenticationMiddlewareHandler` - Validates user authentication
  - `AuthorizationMiddlewareHandler` - Checks user permissions
  - `SecurityChecks` - Performs security validation

### 2. **Builder Pattern**
- **Implementation**: `HttpResponse.HttpResponseBuilder`
- **Purpose**: Constructs complex `HttpResponse` objects with a fluent API
- **Features**: Method chaining for setting status codes, headers, error messages, and response bodies

### 3. **Factory Pattern**
- **Implementation**: `MessageFormatterFactory`
- **Purpose**: Creates appropriate message formatter instances based on message content
- **Supported Formats**:
  - JSON (`JsonMessageFormatter`)
  - XML (`XMLMessageFormatter`)
  - Plain Text (`PlainMessageFormatter`)

### 4. **Facade Pattern**
- **Implementation**: `MessageProcessingFacade`
- **Purpose**: Simplifies the complex subsystem of message analysis, formatting, storage, and processing
- **Encapsulates**: Multiple operations into a single, easy-to-use interface

### 5. **Proxy Pattern**
- **Implementation**: `MessageCachingProxy`
- **Purpose**: Adds caching layer to `ThirdPartyMessageHandlingService`
- **Benefit**: Prevents redundant processing of duplicate messages

### 6. **Singleton Pattern**
- **Implementation**: `Logger`
- **Purpose**: Ensures a single instance of the logging system throughout the application

## 📁 Project Structure

## 🚀 Getting Started

### Prerequisites
- .NET 10 SDK
- C# 14.0 or higher

### Running the Project

1. **Clone the repository**
2. **Navigate to the project directory**
3. **Build the project**
4. **Run the application**

## 🧪 Test Cases

The project includes comprehensive test cases demonstrating different scenarios:

### Test Case 1: Successful Request
- **User**: Authenticated, authorized, security-passed
- **Expected**: Message processed successfully through all middleware

### Test Case 2: Failed Authentication
- **User**: Not authenticated
- **Expected**: Request blocked at authentication middleware

### Test Case 3: Failed Authorization
- **User**: Authenticated but not authorized
- **Expected**: Request blocked at authorization middleware

### Test Case 4: Failed Security Checks
- **User**: Authenticated and authorized but failed security
- **Expected**: Request blocked at security middleware

### Test Case 5: Different Message Formats
- **Tests**: JSON, XML, and Plain text formatting
- **Expected**: Correct formatter applied based on message content


## 🔑 Key Features

- **Modular Architecture**: Each pattern is isolated and can be modified independently
- **Interface-Based Design**: All interfaces follow C# naming conventions (prefixed with `I`)
- **Extensibility**: Easy to add new middleware, formatters, or repositories
- **Separation of Concerns**: Clear distinction between different layers of the application
- **Testability**: Well-structured code that's easy to unit test

## 🎓 Learning Objectives

This project demonstrates:
- How multiple design patterns can work together cohesively
- Real-world application of design patterns beyond textbook examples
- Best practices in C# development
- SOLID principles in action
- Clean code architecture

⭐ If you found this project helpful, please give it a star!
