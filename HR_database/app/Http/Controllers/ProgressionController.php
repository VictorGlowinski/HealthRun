<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Models\Progression;

class ProgressionController extends Controller
{
    public function index(Request $request)
    {
        // cette méthode permet de récupérer la liste des progressions et appel la méthode getProgressions
        $keyword = $request->input('keyword');
        $progressions = Progression::getProgressions($keyword);
        return response()->json($progressions);
    }
    public function store(Request $request)
    {
        // cette méthode permet de créer une progression et appel la méthode createProgression
        $progression = Progression::createProgression($request->all());
        return response()->json($progression, 201);
    }
    public function show($id)
    {
        // cette méthode permet de récupérer une progression par son id et appel la méthode getProgression
        $progression = Progression::getProgression($id);
        if ($progression) {
            return response()->json($progression);
        } else {
            return response()->json(['message' => 'Progression not found'], 404);
        }
    }
    public function update(Request $request, $id)
    {
        // cette méthode permet de mettre à jour une progression et appel la méthode updateProgression
        $progression = Progression::updateProgression($id, $request->all());
        if ($progression) {
            return response()->json($progression);
        } else {
            return response()->json(['message' => 'Progression not found'], 404);
        }
    }
    public function destroy($id)
    {
        // cette méthode permet de supprimer une progression et appel la méthode deleteProgression
        $success = Progression::deleteProgression($id);
        if ($success) {
            return response()->json(['message' => 'Progression deleted']);
        } else {
            return response()->json(['message' => 'Progression not found'], 404);
        }
    }

}
