<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Models\User; 
use Illuminate\Support\Facades\Hash;
use Illuminate\Support\Str;


class AuthController extends Controller
{
    public function auth(Request $request)
    {
        // cette méthode permet de vérifier si l'utilisateur existe dans la base de données
        // si l'utilisateur existe, on génère un token pour lui
        $user = User::where('email', $request->email)->first();
        if (!$user || !Hash::check($request->password, $user->password)) {
            return response()->json([
                'message' => 'Wrong email or password'
            ]);
        }
        // on génère un token pour l'utilisateur
        $token = $user->createToken(Str::random(10))->plainTextToken;
        return response()->json([
            'token' => $token
        ]); 
    }

    public function logout(Request $request)
    {
        // cette méthode permet de déconnecter l'utilisateur
        $request->user()->tokens()->delete(); // Utilise 'tokens()' en minuscule
        return response()->json(['message' => 'Logged out']); 
    }
}
