import { useEffect, useState } from "react";
import Modal from "./Modal";

export default function InProcessModal({
  open, onClose,
  os,                       
  reasonsPlanned = [],     
  reasonsUnplanned = [],    
  onStop, onResume, onFinish, onReprogram
}) {
  const [unplannedId, setUnplannedId] = useState();
  const [plannedId, setPlannedId] = useState();
  const [reasonReprog, setReasonReprog] = useState("");

  useEffect(() => { setReasonReprog(""); }, [open]);

  if (!open || !os) return null;

  return (
    <Modal
      title={`IN-PROCESS · OS ${os.id}`}
      onClose={onClose}
      footer={
        <>
          <button className="btn success" onClick={() => onFinish(os.sessionId)}>Finalizar</button>
          <button className="btn danger" onClick={() => onReprogram(os.id, reasonReprog)}>Reprogramación</button>
          <button className="btn ghost" onClick={onClose}>Close</button>
        </>
      }
    >
      <div className="badge">Etapa: {os.currentStage === 1 ? "Desarme" : "Armado"}</div>

      <h4>UNPLANNED DOWNTIME</h4>
      <select className="select" value={unplannedId ?? ""} onChange={e=>setUnplannedId(Number(e.target.value)||undefined)}>
        <option value="">Seleccione un motivo</option>
        {reasonsUnplanned.map(r => <option key={r.id} value={r.id}>{r.name}</option>)}
      </select>
      <div style={{display:"flex", justifyContent:"flex-end"}}>
        <button
          className="btn warn"
          onClick={() => unplannedId && onStop(os.sessionId, unplannedId)}
        >STOP</button>
      </div>

      <h4>PLANNED DOWNTIME</h4>
      <select className="select" value={plannedId ?? ""} onChange={e=>setPlannedId(Number(e.target.value)||undefined)}>
        <option value="">Seleccione un motivo</option>
        {reasonsPlanned.map(r => <option key={r.id} value={r.id}>{r.name}</option>)}
      </select>
      <div style={{display:"flex", justifyContent:"flex-end"}}>
        <button
          className="btn warn"
          onClick={() => plannedId && onStop(os.sessionId, plannedId)}
        >STOP</button>
      </div>

      <div style={{display:"flex", gap:10, justifyContent:"flex-end"}}>
        <button className="btn ghost" onClick={() => onResume(os.sessionId)}>REANUDAR</button>
      </div>

      <hr/>
      <label>¿Cuál es el motivo de la reprogramación?</label>
      <textarea className="textarea" value={reasonReprog} onChange={e=>setReasonReprog(e.target.value)} />
    </Modal>
  );
}
