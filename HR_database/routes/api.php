<?php

use Illuminate\Http\Request;
use Illuminate\Support\Facades\Route;
use App\Http\Controllers\ClientController;
use App\Http\Controllers\EntraineurController;
use App\Http\Controllers\CategorieController;
use App\Http\Controllers\CommentaireController;
use App\Http\Controllers\PlanController;
use App\Http\Controllers\ObjectifController;
use App\Http\Controllers\PaiementController;
use App\Http\Controllers\ProgressionController;
use App\Http\Controllers\ExerciceController;
use App\Http\Controllers\AuthController;

// Cette permet de se connecter à l'application et de générer un token pour l'utilisateur
Route::post('/login', [AuthController::class, 'auth']);

// Cette permet de se déconnecter de l'application
Route::group(['middleware' => 'auth:sanctum'], function(){
    
    // Cette route permet de se déconnecter de l'application
    Route::post('/logout', [AuthController::class, 'logout'])->middleware('auth:sanctum');
    //Voici toutes les routes des controllers de l'application, qui font le relai entre les routes et les modèles
    Route::apiResource('clients', ClientController::class);
    Route::apiResource('entraineurs', EntraineurController::class);
    Route::apiResource('categories', CategorieController::class);
    Route::apiResource('commentaires', CommentaireController::class);
    Route::apiResource('plans', PlanController::class);
    Route::apiResource('objectifs', ObjectifController::class);
    Route::apiResource('paiements', PaiementController::class);
    Route::apiResource('progressions', ProgressionController::class);
    Route::apiResource('exercices', ExerciceController::class);

});

// Cette route permet de récupérer les informations de l'utilisateur connecté
Route::get('/user', function (Request $request) {
    return $request->user();
})->middleware('auth:sanctum');
