<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Models\Plan;

class PlanController extends Controller
{
    public function index(Request $request)
    {
        // cette méthode permet de récupérer la liste des plans et appel la méthode getPlans
        // de la classe Plan
        $keyword = $request->query('keyword');
        $plans = Plan::getPlans($keyword);
        return response()->json($plans);
    }
    public function store(Request $request)
    {
        // cette méthode permet de créer un plan et appel la méthode createPlan
        $plan = Plan::createPlan($request->all());
        return response()->json($plan, 201);
    }
    public function show($id)
    {
        // cette méthode permet de récupérer un plan par son id et appel la méthode getPlan
        $plan = Plan::getPlan($id);
        if ($plan) {
            return response()->json($plan);
        } else {
            return response()->json(['message' => 'Plan not found'], 404);
        }
    }
    public function update(Request $request, $id)
    {
        // cette méthode permet de mettre à jour un plan et appel la méthode updatePlan
        $plan = Plan::updatePlan($id, $request->all());
        if ($plan) {
            return response()->json($plan);
        } else {
            return response()->json(['message' => 'Plan not found'], 404);
        }
    }
    public function destroy($id)
    {
        // cette méthode permet de supprimer un plan et appel la méthode deletePlan
        $success = Plan::deletePlan($id);
        if ($success) {
            return response()->json(['message' => 'Plan deleted']);
        } else {
            return response()->json(['message' => 'Plan not found'], 404);
        }
    }
    
}
