<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Models\Exercice;

class ExerciceController extends Controller
{
    public function index(Request $request)
    {
        // cette méthode permet de récupérer la liste des exercices et appel la méthode getExercices
        // de la classe Exercice
        $keyword = $request->query('keyword');
        $exercices = Exercice::getExercices($keyword);
        return response()->json($exercices);
    }
    public function store(Request $request)
    {
        // cette méthode permet de créer un exercice et appel la méthode createExercice
        $exercice = Exercice::createExercice($request->all());
        return response()->json($exercice, 201);
    }
    public function show($id)
    {
        // cette méthode permet de récupérer un exercice par son id et appel la méthode getExercice
        $exercice = Exercice::getExercice($id);
        if ($exercice) {
            return response()->json($exercice);
        } else {
            return response()->json(['message' => 'Exercice not found'], 404);
        }
    }
    public function update(Request $request, $id)
    {
        // cette méthode permet de mettre à jour un exercice et appel la méthode updateExercice
        $exercice = Exercice::updateExercice($id, $request->all());
        if ($exercice) {
            return response()->json($exercice);
        } else {
            return response()->json(['message' => 'Exercice not found'], 404);
        }
    }
    public function destroy($id)
    {
        // cette méthode permet de supprimer un exercice et appel la méthode deleteExercice
        $success = Exercice::deleteExercice($id);
        if ($success) {
            return response()->json(['message' => 'Exercice deleted']);
        } else {
            return response()->json(['message' => 'Exercice not found'], 404);
        }
    }

}
