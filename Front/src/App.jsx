import { useEffect, useMemo, useState } from "react";
import "./App.css";
import Column from "./components/Column";
import StageModal from "./components/StageModal";
import InProcessModal from "./components/InProcessModal";
import {
  listByStatus, listActiveSessions, listStopReasons,
  startOrders, finishSessions, stopSession, resumeSession, reprogramOrder
} from "./api";

export default function App() {
  const [todo, setTodo] = useState([]);
  const [inproc, setInproc] = useState([]);
  const [done, setDone] = useState([]);
  const [activeMap, setActiveMap] = useState({}); 

  const [selTodo, setSelTodo] = useState(new Set());       
  const [selInproc, setSelInproc] = useState(new Set());   

  const [stageModal, setStageModal] = useState(false);
  const [reasons, setReasons] = useState([]);
  const reasonsPlanned = reasons.filter(r => r.isPlanned);
  const reasonsUnplanned = reasons.filter(r => !r.isPlanned);

  const [openOS, setOpenOS] = useState(null); 

  const inprocWithSession = useMemo(() =>
    inproc.map(o => ({ ...o, sessionId: activeMap[o.id] ?? null })), [inproc, activeMap]);

  const refresh = async () => {
    const [t, i, d] = await Promise.all([
      listByStatus("todo"),
      listByStatus("inprocess"),
      listByStatus("done"),
    ]);
    setTodo(t); setInproc(i); setDone(d);

    const am = await listActiveSessions();
    const map = {}; am.forEach(x => map[x.orderId] = x.sessionId);
    setActiveMap(map);
  };

  useEffect(() => {
    (async () => {
      setReasons(await listStopReasons());
      await refresh();
    })();
  }, []);

 
  const toggleTodo = (id) => {
    const next = new Set(selTodo); next.has(id) ? next.delete(id) : next.add(id); setSelTodo(next);
  };
  const toggleInproc = (idOrSession) => {
    
    const entry = inprocWithSession.find(x => (x.sessionId ?? x.id) === idOrSession);
    setOpenOS(entry ? { id: entry.id, sessionId: entry.sessionId, currentStage: entry.currentStage } : null);
  };

  
  const openStart = () => {
    if (selTodo.size === 0) return alert("Seleccione OS en TO-DO");
    setStageModal(true);
  };
  const pickStage = async (stage) => {
    await startOrders(Array.from(selTodo), stage);
    setSelTodo(new Set());
    setStageModal(false);
    await refresh();
  };

  const doFinishSelected = async () => {
    if (selInproc.size === 0) return alert("Seleccione sesiones en IN-PROCESS");
    await finishSessions(Array.from(selInproc));
    setSelInproc(new Set());
    await refresh();
  };

  const doStop = async (sessionId, reasonId) => {
    await stopSession(sessionId, reasonId);
    alert(reasonId && reasons.find(r=>r.id===reasonId)?.isPlanned
      ? "PARADA PLANIFICADA: Se ha enviado notificación a Planeamiento."
      : "PARADA NO PLANIFICADA");
    await refresh();
  };
  const doResume = async (sessionId) => {
    await resumeSession(sessionId);
    await refresh();
  };
  const doFinish = async (sessionId) => {
    await finishSessions([sessionId]);
    setOpenOS(null);
    await refresh();
  };
  const doReprogram = async (orderId, text) => {
    if (!text?.trim()) return alert("Escriba el motivo de reprogramación");
    await reprogramOrder(orderId, text.trim());
    alert("OS reprogramada. Se notificó a Planeamiento.");
    setOpenOS(null);
    await refresh();
  };

  return (
    <div className="app">
      <div className="header">
        <h3>PANEL PRINCIPAL</h3>
      </div>

      <div className="board">
        <Column
          className="col--todo"
          title="TO DO"
          showRefresh={true}
          onRefresh={refresh}
          items={todo}
          kind="todo"
          getKey={(x)=>x.id}
          selected={selTodo}
          onToggle={toggleTodo}
        />

        <Column
          className="col--inproc"
          title="IN PROCESS"
          items={inprocWithSession}
          kind="inproc"
          getKey={(x)=>x.sessionId ?? x.id}
          selected={selInproc} 
          onToggle={(k)=>toggleInproc(k)}
        />

        <Column
          className="col--done"
          title="DONE"
          items={done}
          kind="done"
          getKey={(x)=>x.id}
          selected={new Set()}
          onToggle={()=>{}}
        />
      </div>

      <div className="footer-actions">
        <button className="btn primary" onClick={openStart}>INICIAR ➜</button>
        <button className="btn success" onClick={doFinishSelected}>FIN ➜</button>
        <button className="btn ghost" onClick={refresh}>🔄 Refresh</button>
      </div>

      <StageModal
        open={stageModal}
        onClose={()=>setStageModal(false)}
        onPick={pickStage}
      />

      <InProcessModal
        open={!!openOS}
        onClose={()=>setOpenOS(null)}
        os={openOS}
        reasonsPlanned={reasonsPlanned}
        reasonsUnplanned={reasonsUnplanned}
        onStop={doStop}
        onResume={doResume}
        onFinish={doFinish}
        onReprogram={doReprogram}
      />
    </div>
  );
}
