<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Models\Entraineur;

class EntraineurController extends Controller
{
    //
    public function index(Request $request)
    {
        // cette méthode permet de récupérer la liste des entraineurs et appel la méthode getEntraineurs
        $keyword = $request->query('keyword');
        $entraineurs = Entraineur::getEntraineurs($keyword);
        return response()->json($entraineurs);
    }

    public function store(Request $request)
    {
        // cette méthode permet de créer un entraineur et appel la méthode createEntraineur
        $entraineur = Entraineur::createEntraineur($request->all());
        return response()->json($entraineur, 201);
    }

    public function show($id)
    {
        // cette méthode permet de récupérer un entraineur par son id et appel la méthode getEntraineur
        $entraineur = Entraineur::getEntraineur($id);
        if ($entraineur) {
            return response()->json($entraineur);
        } else {
            return response()->json(['message' => 'Entraineur not found'], 404);
        }
    }

    public function update(Request $request, $id)
    {
        // cette méthode permet de mettre à jour un entraineur et appel la méthode updateEntraineur
        $entraineur = Entraineur::updateEntraineur($id, $request->all());
        if ($entraineur) {
            return response()->json($entraineur);
        } else {
            return response()->json(['message' => 'Entraineur not found'], 404);
        }
    }

    public function destroy($id)
    {
        // cette méthode permet de supprimer un entraineur et appel la méthode deleteEntraineur
        
        $success = Entraineur::deleteEntraineur($id);
        if ($success) {
            return response()->json(['message' => 'Entraineur deleted']);
        } else {
            return response()->json(['message' => 'Entraineur not found'], 404);
        }
    }
}
